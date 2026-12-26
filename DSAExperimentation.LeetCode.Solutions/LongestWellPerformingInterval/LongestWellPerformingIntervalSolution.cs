using DSAExperimentation.Operations.Monoids.Groups;
using DSAExperimentation.Operations.Semirings;
using DSAExperimentation.Relations.Graphs.Acyclic.Folding.PathSums;
using DSAExperimentation.Relations.Graphs.Properties;
using DSAExperimentation.Relations.Joins.Earlier;
using DSAExperimentation.Relations.Joins.Stretches;
using DSAExperimentation.Relations.Maps;

namespace DSAExperimentation.LeetCode.Solutions.LongestWellPerformingInterval;

// LeetCode 1124. Longest Well-Performing Interval: score each day +1 when
// hours[i] > 8 and -1 otherwise, then find the longest interval whose total score
// is positive. An interval (i, j] qualifies iff prefixScore[j] > prefixScore[i],
// so the longest one either starts at index 0 (whenever the running score is
// already positive) or ends where the running score last matched EXACTLY one less
// than the current score - the earliest such index, since a later match of the same
// score value could only shorten the span.
//
// In other words: a longest interval is the longest beginning with a positive score, or
// the longest interval that scores exactly 1. For let the score up to j be 0 or less, and
// a longest interval begin at i, where the score is lower. The score starts at 0 and goes
// by ones, so before it came down to that it passed the value just below the one at j.
// The second kind is 560's sum over stretches, asked for a length instead of a number.
[LeetCodeQuestion("longest-well-performing-interval", LeetCodeAnswerOrder.AsWritten)]
internal static class LongestWellPerformingIntervalSolution
{
    // LeetCode's definition of a tiring day: strictly more than 8 hours worked.
    private const int TiringThreshold = 8;

    // The textbook answer: every start/end pair, re-summing the +1/-1 score as the
    // interval extends - O(n^2), deliberately without this repo's primitives. The
    // arm the prefix-score strategy below has to justify itself against.
    [StrategyRoles(StrategyRole.Reference)]
    public static int LongestWpiByBruteForce(int[] hours)
    {
        var longest = 0;

        for (var start = 0; start < hours.Length; start++)
        {
            var intervalLength = LongestIntervalFrom(hours, start);
            longest = Math.Max(longest, intervalLength);
        }

        return longest;
    }

    // The longest positive-score interval that begins at start, which is simply the
    // last end index at which the running score is still positive.
    private static int LongestIntervalFrom(int[] hours, int start)
    {
        var score = 0;
        var longest = 0;

        for (var end = start; end < hours.Length; end++)
        {
            score += Tiring(hours[end]);

            if (score > 0)
            {
                longest = end - start + 1;
            }
        }

        return longest;
    }

    private static int Tiring(int hour) => hour > TiringThreshold ? 1 : -1;

    // This repo's own HashMap<int,int> (running score -> earliest index it was first
    // seen at) - the exact "first occurrence index" shape
    // ContinuousSubarraySumSolution uses for "% K == 0", with the target relation
    // "> 0" instead. One pass, O(n).
    [StrategyRoles(StrategyRole.Interview)]
    public static int LongestWpiByPrefixScoreMap(int[] hours)
    {
        var firstIndexByScore = new HashMap<int, int>();
        var tracker = new ScoreTracker();

        for (var i = 0; i < hours.Length; i++)
        {
            tracker.AdvanceDay(i, hours[i], firstIndexByScore);
        }

        return tracker.Longest;
    }

    [StrategyRoles(StrategyRole.Composed)]
    public static int LongestWpiByStretchSum(int[] hours)
    {
        var scores = Array.ConvertAll(hours, Tiring);
        var longestOfOne = new StretchSum<
            int, int, int, MaxPlus<int>,
            TotalInGroup<int, int, Addition<int>, OwnValue<int>>,
            LengthInSteps,
            SummedPositions<int, int, MaxPlus<int>, HashVertexMap<int, int>>>(
            new(1, default), default, new(new())).Along(scores);

        return Math.Max(LongestPositiveBeginning(scores), longestOfOne);
    }

    private static int LongestPositiveBeginning(int[] scores)
    {
        var score = 0;
        var longest = 0;

        for (var day = 0; day < scores.Length; day++)
        {
            score += scores[day];
            longest = score > 0 ? day + 1 : longest;
        }

        return longest;
    }

    // The running score and the best interval seen so far, advanced one day at a
    // time against the first-occurrence map.
    private sealed class ScoreTracker
    {
        private int _score;

        public int Longest { get; private set; }

        public void AdvanceDay(
            int dayIndex, int hour, HashMap<int, int> firstIndexByScore)
        {
            _score += Tiring(hour);

            if (_score > 0)
            {
                Longest = dayIndex + 1;
                return;
            }

            if (firstIndexByScore.TryGetValue(_score - 1, out var priorIndex))
            {
                Longest = Math.Max(Longest, dayIndex - priorIndex);
            }

            if (!firstIndexByScore.HasKey(_score))
            {
                firstIndexByScore.Set(_score, dayIndex);
            }
        }
    }
}
