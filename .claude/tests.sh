#!/usr/bin/env bash
# Which tests to run, and when (AGENTS.md, "Tests and benchmarks"). Build first: nothing here builds.
#
#   bash .claude/tests.sh affected [base]    while working: the tests that a change can reach (default: since the last commit)
#   bash .claude/tests.sh benchmarks [base]  names the benchmark classes whose timed code the change touches; runs nothing
#   bash .claude/tests.sh all                once, at the end of the request: every test, in parts, some at a time
#
# LIST=1 only prints what would run. JOBS=n runs n parts at a time (default 4).
set -u
cd "$(dirname "$0")/.." || exit 2
mode="${1:-}"; base="${2:-HEAD}"
logs="TestResults/parts"; export logs # ignored by git, and each run writes over the last one
name='FullyQualifiedName'
bench='DSAExperimentation.Benchmarks.Tests'

# One part: a name, a test project and a filter. Its log is read as well as its exit code, because a part that was cut off
# still prints "Passed!" with the count it got to.
part() {
  if [ -n "$3" ]; then set -- "$1" "$2" --filter "$3"; else set -- "$1" "$2"; fi
  local label="$1" project="$2"; shift 2
  timeout 1500 dotnet test "$project" --no-build -v q --nologo "$@" > "$logs/$label.log" 2>&1
  local code=$? verdict="passed"
  { [ $code -ne 0 ] || grep -q 'Aborted' "$logs/$label.log"; } && verdict="FAILED (exit $code)"
  local count; count=$(grep -oE 'Passed: +[0-9]+' "$logs/$label.log" | grep -oE '[0-9]+' | awk '{s+=$1} END{print s+0}')
  echo "$label: $verdict, $count tests"
  [ "$verdict" = passed ] || grep -E '\[FAIL\]|error|Aborted' "$logs/$label.log" | cut -c1-200 | head -20
}
export -f part

run() { # reads name, project, filter, each ended by a zero byte
  if [ -n "${LIST:-}" ]; then xargs -0 -r -n 3 printf '%s: %s %s\n' | cut -c1-600; return 0; fi
  mkdir -p "$logs"
  xargs -0 -r -n 3 -P "${JOBS:-4}" bash -c 'part "$1" "$2" "$3"' _ | tee "$logs/summary"
  echo "$(grep -oE '[0-9]+ tests' "$logs/summary" | awk '{s+=$1} END{print s+0}') tests passed; logs in $logs"
  ! grep -q FAILED "$logs/summary"
}
emit() { printf '%s\0%s\0%s\0' "$1" "$2" "$3"; }

# What changed since the base. A code file in which only comments changed is kept out of "code": no test of behaviour can
# notice it.
look() {
  quiet="-c core.safecrlf=false"
  created=$(git ls-files --others --exclude-standard)
  files=$({ git $quiet diff --name-only "$base"; echo "$created"; } | sort -u)
  code=$({ git $quiet diff --name-only --diff-filter=d -G '^[[:space:]]*([^/[:space:]]|/[^/])' "$base" -- '*.cs'; echo "$created" | grep '\.cs$'; } | sort -u)
  types=$(echo "$code" | grep -vE '\.Tests/|^$' | xargs -r -n 40 basename -a | sed 's/\..*//' | sort -u)
}
# The files under a path whose code names a changed type. What stands behind // on a line is not code.
naming() { [ -z "$types" ] || git grep -lE "^[^/]*\\b($(echo $types | tr ' ' '|'))\\b" -- "$@"; }
timed() { # the benchmark classes whose timed code names a changed type, or changed itself
  { naming 'DSAExperimentation.Benchmarks/*.cs'; echo "$code" | grep '^DSAExperimentation.Benchmarks/'; } |
    grep 'Benchmarks\.cs$' | classes_of
}
classes_of() { grep -v '^$' | xargs -r -n 40 basename -a | sed 's/\..*//' | sort -u; }

case "$mode" in
affected)
  look
  # BenchmarkArmsTests checks every benchmark there is, so it is asked about the ones that changed and not run whole.
  arms=$(timed)
  if [ "$(echo "$arms" | wc -l)" -gt 60 ]; then
    echo "$(echo "$arms" | wc -l) benchmarks name a changed type: too many to check here, so the full run at the end does." >&2
    arms=""
  fi
  arms=$(echo "$arms" | grep -v '^$' | sed 's/^/DisplayName~/' | paste -sd'|')
  tests=$({ naming '*.Tests/*.cs'; echo "$code" | grep '\.Tests/'; } | grep -E '(Tests?|Laws)\.cs$' | grep -v '/BenchmarkArmsTests\.cs$' | sort -u)
  {
    for project in $(echo "$tests" | cut -d/ -f1 | sort -u); do
      own=$(echo "$tests" | grep "^$project/" | classes_of)
      if [ "$(echo "$own" | wc -l)" -gt 150 ]; then emit "${project#DSAExperimentation.}" "$project" ""
      else emit "${project#DSAExperimentation.}" "$project" "$(echo "$own" | sed "s/^/$name~./" | paste -sd'|')"; fi
    done
    [ -n "$arms" ] && emit arms $bench "$name~BenchmarkArmsTests&($arms)"
    echo "$files" | grep -qE '\.(cs|csproj|props)$' &&
      emit architecture DSAExperimentation.Tests "$name~DSAExperimentation.Tests.Architecture."
    echo "$files" | grep -qE '^[^/]+\.(md|json)$|^\.claude/.*\.md$' && {
      emit documents DSAExperimentation.Learning.Tests "$name~ReferenceDocumentsTests|$name~WorklistTests|$name~LinkIntegrityTests"
      emit citations DSAExperimentation.Tests "$name~SectionCitationTests|$name~FieldCoverageTests"
    }
  } | run ;;
benchmarks)
  look
  found=$(timed)
  [ -n "$found" ] && echo "$found" || echo "No benchmark times code that changed." ;;
all)
  arms="$name~BenchmarkArmsTests"
  small="($arms.Arms_SmallestParameters|$arms.Arms_AnswersThatDiffer)"
  {
    # Longest first. BenchmarkArmsTests is split by method, and "arms-rest" takes a method that is new.
    emit arms-rebuilt-catalog $bench "$arms.Arms_RebuiltHarness&DisplayName~Catalog"
    emit arms-same $bench "$arms.Arms_SameHarness"
    emit fingerprints $bench "$name~TwoProcesses_BuildTheSameFingerprints"
    emit arms-setup $bench "$arms.Setup_"
    emit library DSAExperimentation.Tests ""
    emit learning DSAExperimentation.Learning.Tests ""
    emit solutions DSAExperimentation.LeetCode.Solutions.Tests ""
    emit arms-rebuilt $bench "$arms.Arms_RebuiltHarness&DisplayName!~Catalog"
    emit arms-small-catalog $bench "$small&DisplayName~Catalog"
    emit arms-small $bench "$small&DisplayName!~Catalog"
    emit arms-rest $bench "$arms&$name!~Arms_RebuiltHarness&$name!~Arms_SameHarness&$name!~Setup_&$name!~Arms_SmallestParameters&$name!~Arms_AnswersThatDiffer"
    emit benchmarks-rest $bench "$name!~BenchmarkArmsTests&$name!~TwoProcesses_BuildTheSameFingerprints"
    for project in *.Tests; do
      case "$project" in $bench | DSAExperimentation.Tests | DSAExperimentation.Learning.Tests | DSAExperimentation.LeetCode.Solutions.Tests) ;;
      *) emit "${project#DSAExperimentation.}" "$project" "" ;; esac
    done
  } | run ;;
*) sed -n '2,9p' "$0" | sed 's/^# \{0,1\}//'; exit 2 ;;
esac
