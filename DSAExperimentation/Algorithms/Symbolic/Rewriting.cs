using DSAExperimentation.DataStructures.Symbolic;

namespace DSAExperimentation.Algorithms.Symbolic;

/// <summary>A directed term rewrite rule left → right with pattern variables.</summary>
/// <param name="Left">The pattern.</param>
/// <param name="Right">The replacement.</param>
public sealed record RewriteRule(Term Left, Term Right);

// A term can have many reducts: any rule may apply at any subterm. The two normalizers follow one path through them and
// so return only when that path ends. Confluence is a statement about all of them.
/// <summary>An innermost/outermost term-rewriting normalizer and confluence check.</summary>
public sealed class RewriteSystem
{
    private readonly IReadOnlyList<RewriteRule> _rules;

    /// <summary>Builds a rewrite system from ordered rules.</summary>
    /// <param name="rules">
    /// The rewrite rules. A left side is not a bare variable and contains every variable of its right side.
    /// </param>
    public RewriteSystem(IReadOnlyList<RewriteRule> rules)
    {
        ArgumentNullException.ThrowIfNull(rules);
        if (rules.Any(rule => rule.Left.IsVariable || Variables(rule.Right).Except(Variables(rule.Left)).Any()))
        {
            throw new ArgumentException(
                "A left side must not be a variable and must contain every variable of its right side.", nameof(rules));
        }

        _rules = [.. rules];
    }

    /// <summary>Normalizes a term with innermost-leftmost rewriting.</summary>
    /// <param name="term">The input term.</param>
    /// <returns>The normal form.</returns>
    public Term NormalizeInnermost(Term term)
    {
        var normalizedArguments = term.Arguments.Select(NormalizeInnermost).ToArray();
        var current = normalizedArguments.SequenceEqual(term.Arguments)
            ? term
            : new Term(term.Symbol, normalizedArguments);

        return RootReducts(current).FirstOrDefault() is { } rewritten ? NormalizeInnermost(rewritten) : current;
    }

    /// <summary>Normalizes a term with outermost-leftmost rewriting.</summary>
    /// <param name="term">The input term.</param>
    /// <returns>The normal form.</returns>
    public Term NormalizeOutermost(Term term)
    {
        while (Reducts(term).FirstOrDefault() is { } rewritten)
        {
            term = rewritten;
        }

        return term;
    }

    /// <summary>
    /// Decides whether any two terms that this one rewrites to can be rewritten to a common term, by any rules at any
    /// subterms.
    /// </summary>
    /// <param name="term">The term.</param>
    /// <param name="maximumTerms">The number of terms to visit before giving up.</param>
    /// <returns>True when the system is confluent on the term.</returns>
    /// <exception cref="InvalidOperationException">The term rewrites to more terms than the maximum.</exception>
    public bool IsConfluentOn(Term term, int maximumTerms = 10_000)
    {
        ArgumentNullException.ThrowIfNull(term);
        var sources = new Dictionary<Term, List<Term>> { [term] = [] };
        var pending = new Queue<Term>([term]);

        while (pending.TryDequeue(out var current))
        {
            foreach (var reduct in Reducts(current))
            {
                if (!sources.TryGetValue(reduct, out var known))
                {
                    if (sources.Count >= maximumTerms)
                    {
                        throw new InvalidOperationException($"The term rewrites to more than {maximumTerms} terms.");
                    }

                    sources[reduct] = known = [];
                    pending.Enqueue(reduct);
                }

                known.Add(current);
            }
        }

        // Among finitely many terms, any two can meet exactly when all can reach one and the same term. Suppose there
        // is such a term. The walk backwards that first finds it started at a term it rewrites to, which all can
        // reach as well. That walk covers everything, so it is the last one.
        var walked = new HashSet<Term>();
        var last = term;
        foreach (var start in sources.Keys.Where(start => !walked.Contains(start)))
        {
            WalkBack(start, walked);
            last = start;
        }

        return WalkBack(last, []).Count == sources.Count;

        HashSet<Term> WalkBack(Term start, HashSet<Term> seen)
        {
            var open = new Stack<Term>([start]);
            while (open.TryPop(out var current))
            {
                if (seen.Add(current))
                {
                    foreach (var source in sources[current])
                    {
                        open.Push(source);
                    }
                }
            }

            return seen;
        }
    }

    // Every result of one step, the outermost and leftmost first.
    private IEnumerable<Term> Reducts(Term term)
    {
        foreach (var rewritten in RootReducts(term))
        {
            yield return rewritten;
        }

        for (var index = 0; index < term.Arguments.Count; index++)
        {
            foreach (var argument in Reducts(term.Arguments[index]))
            {
                yield return new Term(term.Symbol, [.. term.Arguments.Take(index), argument, .. term.Arguments.Skip(index + 1)]);
            }
        }
    }

    private IEnumerable<Term> RootReducts(Term term)
    {
        foreach (var rule in _rules)
        {
            var substitution = new Dictionary<string, Term>(StringComparer.Ordinal);

            if (TryMatch(rule.Left, term, substitution))
            {
                yield return Instantiate(rule.Right, substitution);
            }
        }
    }

    // Replaces the rule's variables once. The terms put in their place may have variables of the same names, which
    // belong to the rewritten term and stay as they are.
    private static Term Instantiate(Term pattern, Dictionary<string, Term> substitution) =>
        pattern.IsVariable
            ? substitution[pattern.Symbol]
            : new Term(pattern.Symbol, [.. pattern.Arguments.Select(argument => Instantiate(argument, substitution))]);

    private static IEnumerable<string> Variables(Term term) =>
        term.IsVariable ? [term.Symbol] : term.Arguments.SelectMany(Variables);

    private static bool TryMatch(Term pattern, Term term, Dictionary<string, Term> substitution)
    {
        if (pattern.IsVariable)
        {
            if (substitution.TryGetValue(pattern.Symbol, out var existing))
            {
                return existing.Equals(term);
            }

            substitution[pattern.Symbol] = term;
            return true;
        }

        if (pattern.Symbol != term.Symbol || pattern.Arguments.Count != term.Arguments.Count)
        {
            return false;
        }

        for (var index = 0; index < pattern.Arguments.Count; index++)
        {
            if (!TryMatch(pattern.Arguments[index], term.Arguments[index], substitution))
            {
                return false;
            }
        }

        return true;
    }
}

/// <summary>A DPLL/CDCL surface for finite CNF satisfiability.</summary>
public static class CnfSat
{
    /// <summary>A satisfiability result with a model when satisfiable and CDCL counters.</summary>
    /// <param name="Satisfiable">Whether the formula is satisfiable.</param>
    /// <param name="Assignment">A satisfying assignment when satisfiable.</param>
    /// <param name="Conflicts">The number of conflicts encountered by CDCL.</param>
    /// <param name="LearnedClauses">The number of learned clauses in CDCL.</param>
    /// <param name="Backjumps">The number of conflicts after which CDCL undid more than one decision.</param>
    public sealed record Result(
        bool Satisfiable,
        IReadOnlyDictionary<int, bool> Assignment,
        int Conflicts = 0,
        int LearnedClauses = 0,
        int Backjumps = 0);

    /// <summary>Decides CNF satisfiability by DPLL unit propagation and backtracking.</summary>
    /// <param name="clauses">Clauses of signed integer literals.</param>
    /// <returns>The satisfiability result.</returns>
    public static Result Dpll(IReadOnlyList<int[]> clauses) =>
        Solve(clauses, new Dictionary<int, bool>(), useCdclOrder: false);

    /// <summary>Decides CNF satisfiability by CDCL with watched literals, clause learning and backjumping.</summary>
    /// <param name="clauses">Clauses of signed integer literals.</param>
    /// <returns>The satisfiability result.</returns>
    public static Result Cdcl(IReadOnlyList<int[]> clauses)
    {
        ArgumentNullException.ThrowIfNull(clauses);
        return new CdclSolver(clauses).Solve();
    }

    private sealed class CdclSolver
    {
        private readonly List<int[]> _clauses = [];
        private readonly Dictionary<int, List<int>> _watches = [];
        private readonly int[] _value;
        private readonly int[] _level;
        private readonly int[] _reason;
        private readonly List<int> _trail = [];
        private readonly List<int> _trailLimits = [0];
        private readonly int _maxVariable;
        private int _currentLevel;
        private int _conflicts;
        private int _learnedCount;
        private int _backjumps;

        public CdclSolver(IReadOnlyList<int[]> clauses)
        {
            _maxVariable = clauses.SelectMany(clause => clause).Select(Math.Abs).DefaultIfEmpty(0).Max();
            _value = new int[_maxVariable + 1];
            _level = new int[_maxVariable + 1];
            _reason = Enumerable.Repeat(-1, _maxVariable + 1).ToArray();
            foreach (var clause in clauses)
            {
                ArgumentNullException.ThrowIfNull(clause);
                _clauses.Add((int[])clause.Clone());
            }

            for (var index = 0; index < _clauses.Count; index++)
            {
                AddWatches(index);
            }
        }

        public Result Solve()
        {
            if (_clauses.Any(clause => clause.Length == 0))
            {
                return Unsat();
            }

            for (var index = 0; index < _clauses.Count; index++)
            {
                if (_clauses[index].Length == 1
                    && !Assign(_clauses[index][0], index, 0))
                {
                    return Unsat();
                }
            }

            if (Propagate() >= 0)
            {
                return Unsat();
            }

            while (true)
            {
                var conflictClause = Propagate();
                if (conflictClause >= 0)
                {
                    _conflicts++;
                    if (_currentLevel == 0)
                    {
                        return Unsat();
                    }

                    var (learned, backLevel) = Analyze(conflictClause);
                    var previousLevel = _currentLevel;
                    CancelUntil(backLevel);
                    _clauses.Add([.. learned]);
                    var learnedIndex = _clauses.Count - 1;
                    AddWatches(learnedIndex);
                    _learnedCount++;

                    // Going back one level is what plain backtracking does. A backjump skips a decision.
                    if (backLevel < previousLevel - 1)
                    {
                        _backjumps++;
                    }

                    if (!Assign(learned[0], learnedIndex, _currentLevel))
                    {
                        return Unsat();
                    }

                    continue;
                }

                var openLiteral = FindOpenLiteral();
                if (openLiteral == 0)
                {
                    return Satisfied();
                }

                _currentLevel++;
                _trailLimits.Add(_trail.Count);
                if (!Assign(openLiteral, -1, _currentLevel))
                {
                    return Unsat();
                }
            }
        }

        private void AddWatches(int clauseIndex)
        {
            var clause = _clauses[clauseIndex];
            if (clause.Length == 0)
            {
                return;
            }

            Watch(clause[0], clauseIndex);
            if (clause.Length >= 2)
            {
                Watch(clause[1], clauseIndex);
            }
        }

        private void Watch(int literal, int clauseIndex)
        {
            if (!_watches.TryGetValue(literal, out var watchers))
            {
                watchers = [];
                _watches[literal] = watchers;
            }

            watchers.Add(clauseIndex);
        }

        private bool Assign(int literal, int reason, int level)
        {
            var variable = Math.Abs(literal);
            var value = literal > 0 ? 1 : -1;
            if (_value[variable] != 0)
            {
                return _value[variable] == value;
            }

            _value[variable] = value;
            _level[variable] = level;
            _reason[variable] = reason;
            _trail.Add(literal);
            return true;
        }

        private int Propagate()
        {
            var head = 0;
            while (head < _trail.Count)
            {
                var trueLiteral = _trail[head++];
                var falseLiteral = -trueLiteral;
                if (!_watches.TryGetValue(falseLiteral, out var watchers))
                {
                    continue;
                }

                var kept = new List<int>();
                for (var index = 0; index < watchers.Count; index++)
                {
                    var clauseIndex = watchers[index];
                    var clause = _clauses[clauseIndex];
                    if (clause.Length == 1)
                    {
                        kept.Add(clauseIndex);
                        if (clause[0] == falseLiteral)
                        {
                            RestoreWatchers(falseLiteral, kept, watchers, index);
                            return clauseIndex;
                        }

                        continue;
                    }

                    if (clause[0] != falseLiteral)
                    {
                        if (clause[1] == falseLiteral)
                        {
                            (clause[0], clause[1]) = (clause[1], clause[0]);
                        }
                        else
                        {
                            kept.Add(clauseIndex);
                            continue;
                        }
                    }

                    var other = clause[1];
                    if (IsTrue(other))
                    {
                        kept.Add(clauseIndex);
                        continue;
                    }

                    var moved = false;
                    for (var candidate = 2; candidate < clause.Length; candidate++)
                    {
                        if (!IsFalse(clause[candidate]))
                        {
                            (clause[0], clause[candidate]) = (clause[candidate], clause[0]);
                            Watch(clause[0], clauseIndex);
                            moved = true;
                            break;
                        }
                    }

                    if (moved)
                    {
                        continue;
                    }

                    kept.Add(clauseIndex);
                    if (IsFalse(other))
                    {
                        RestoreWatchers(falseLiteral, kept, watchers, index);
                        return clauseIndex;
                    }

                    if (!IsTrue(other) && !Assign(other, clauseIndex, _currentLevel))
                    {
                        RestoreWatchers(falseLiteral, kept, watchers, index);
                        return clauseIndex;
                    }
                }

                if (kept.Count > 0)
                {
                    _watches[falseLiteral] = kept;
                }
                else
                {
                    _watches.Remove(falseLiteral);
                }
            }

            return -1;
        }

        private void RestoreWatchers(int literal, List<int> kept, List<int> watchers, int processedIndex)
        {
            kept.AddRange(watchers.Skip(processedIndex + 1));
            if (kept.Count > 0)
            {
                _watches[literal] = kept;
            }
            else
            {
                _watches.Remove(literal);
            }
        }

        private (List<int> Learned, int BackLevel) Analyze(int conflictClause)
        {
            var learned = new List<int>();
            var seen = new bool[_maxVariable + 1];
            var pathCount = 0;
            var resolved = 0;
            var clauseIndex = conflictClause;
            var trailIndex = _trail.Count - 1;
            while (true)
            {
                var clause = _clauses[clauseIndex];
                foreach (var literal in clause)
                {
                    var variable = Math.Abs(literal);
                    if (variable == resolved)
                    {
                        continue;
                    }

                    if (seen[variable] || _level[variable] == 0)
                    {
                        continue;
                    }

                    seen[variable] = true;
                    if (_level[variable] >= _currentLevel)
                    {
                        pathCount++;
                    }
                    else
                    {
                        learned.Add(literal);
                    }
                }

                while (trailIndex >= 0 && !seen[Math.Abs(_trail[trailIndex])])
                {
                    trailIndex--;
                }

                var pivot = _trail[trailIndex];
                trailIndex--;
                resolved = Math.Abs(pivot);
                seen[resolved] = false;
                pathCount--;
                if (pathCount <= 0)
                {
                    var asserting = -pivot;
                    var result = new List<int> { asserting };
                    result.AddRange(learned);
                    var backLevel = 0;
                    foreach (var literal in learned)
                    {
                        backLevel = Math.Max(backLevel, _level[Math.Abs(literal)]);
                    }

                    return (result, backLevel);
                }

                clauseIndex = _reason[resolved];
            }
        }

        private void CancelUntil(int level)
        {
            var target = level + 1 < _trailLimits.Count ? _trailLimits[level + 1] : _trail.Count;
            for (var index = _trail.Count - 1; index >= target; index--)
            {
                var variable = Math.Abs(_trail[index]);
                _value[variable] = 0;
                _level[variable] = 0;
                _reason[variable] = -1;
            }

            if (target < _trail.Count)
            {
                _trail.RemoveRange(target, _trail.Count - target);
            }

            if (_trailLimits.Count > level + 1)
            {
                _trailLimits.RemoveRange(level + 1, _trailLimits.Count - (level + 1));
            }

            _currentLevel = level;
        }

        private int FindOpenLiteral()
        {
            foreach (var clause in _clauses)
            {
                var satisfied = false;
                var unassigned = 0;
                foreach (var literal in clause)
                {
                    if (IsTrue(literal))
                    {
                        satisfied = true;
                        break;
                    }

                    if (!IsFalse(literal))
                    {
                        unassigned = literal;
                    }
                }

                if (!satisfied && unassigned != 0)
                {
                    return unassigned;
                }
            }

            return 0;
        }

        private bool IsTrue(int literal)
        {
            var value = _value[Math.Abs(literal)];
            return value != 0 && ((literal > 0 && value > 0) || (literal < 0 && value < 0));
        }

        private bool IsFalse(int literal)
        {
            var value = _value[Math.Abs(literal)];
            return value != 0 && ((literal > 0 && value < 0) || (literal < 0 && value > 0));
        }

        private Result Satisfied()
        {
            var assignment = new Dictionary<int, bool>();
            for (var variable = 1; variable <= _maxVariable; variable++)
            {
                assignment[variable] = _value[variable] > 0;
            }

            return new Result(true, assignment, _conflicts, _learnedCount, _backjumps);
        }

        private Result Unsat() =>
            new(false, new Dictionary<int, bool>(), _conflicts, _learnedCount, _backjumps);
    }

    private static Result Solve(IReadOnlyList<int[]> clauses, Dictionary<int, bool> assignment, bool useCdclOrder)
    {
        while (true)
        {
            var unit = clauses
                .Where(clause => !SatAssignment.ClauseSatisfied(clause, assignment, out var unassigned) && unassigned == 1)
                .Select(clause => clause.First(literal => !assignment.ContainsKey(Math.Abs(literal))))
                .FirstOrDefault();

            if (unit == 0)
            {
                break;
            }

            var variable = Math.Abs(unit);
            var value = unit > 0;

            if (assignment.TryGetValue(variable, out var existing) && existing != value)
            {
                return new Result(false, new Dictionary<int, bool>());
            }

            assignment[variable] = value;
        }

        foreach (var clause in clauses)
        {
            if (SatAssignment.ClauseSatisfied(clause, assignment, out var unassigned) == false && unassigned == 0)
            {
                return new Result(false, new Dictionary<int, bool>());
            }
        }

        var open = clauses.FirstOrDefault(clause => !SatAssignment.ClauseSatisfied(clause, assignment, out _));

        if (open is null)
        {
            return new Result(true, new Dictionary<int, bool>(assignment));
        }

        var selected = open.First(literal => !assignment.ContainsKey(Math.Abs(literal)));
        var variableChoice = Math.Abs(selected);

        foreach (var branchValue in useCdclOrder ? new[] { true, false } : new[] { false, true })
        {
            var copy = new Dictionary<int, bool>(assignment) { [variableChoice] = branchValue };
            var result = Solve(clauses, copy, useCdclOrder);

            if (result.Satisfiable)
            {
                return result;
            }
        }

        return new Result(false, new Dictionary<int, bool>());
    }
}

/// <summary>Clause helpers for CNF evaluation.</summary>
public static class SatAssignment
{
    /// <summary>Checks whether a clause is satisfied and count its unassigned literals.</summary>
    /// <param name="clause">The clause.</param>
    /// <param name="assignment">The partial assignment.</param>
    /// <param name="unassigned">The number of unassigned literals.</param>
    /// <returns>True when satisfied.</returns>
    public static bool ClauseSatisfied(int[] clause, IReadOnlyDictionary<int, bool> assignment, out int unassigned)
    {
        unassigned = 0;

        foreach (var literal in clause)
        {
            var variable = Math.Abs(literal);

            if (!assignment.TryGetValue(variable, out var value))
            {
                unassigned++;
                continue;
            }

            if (literal > 0 ? value : !value)
            {
                return true;
            }
        }

        return false;
    }
}
