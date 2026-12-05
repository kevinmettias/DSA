using System.Numerics;

namespace DSAExperimentation.LeetCode.Solutions.BaseballGame;

// LC 682's promise about its input: the test cases are generated such that the answer and all
// intermediate calculations fit in a 32-bit integer, and that every operation is valid. LeetCode's
// judge never poses another, so the strategies replay the record in int. Generated cases do not
// always keep the promise - a "D"/"+" chain doubles and sums the record past int - so a harness that
// runs them asks this first.
internal static class BaseballGamePromise
{
    public static bool IsKeptBy(string[] operations)
    {
        var record = new List<BigInteger>();

        foreach (var op in operations)
        {
            if (!TryApply(op, record))
            {
                return false;
            }
        }

        var total = BigInteger.Zero;

        foreach (var score in record)
        {
            total += score;

            if (!IsWithinIntRange(total))
            {
                return false;
            }
        }

        return true;
    }

    // One operation against the record; false when it cannot be applied or its score leaves int.
    private static bool TryApply(string op, List<BigInteger> record)
    {
        switch (op)
        {
            // The problem's own operation words; each means only itself.
            case "C":
                return record.Count >= 1 && TryRemoveLast(record);
            case "D":
                if (record.Count < 1)
                {
                    return false;
                }

                return TryPush(record, record[^1] * 2);
            case "+":
                if (record.Count < 2)
                {
                    return false;
                }

                return TryPush(record, record[^1] + record[^2]);
            default:
                if (!BigInteger.TryParse(op, out var score))
                {
                    return false;
                }

                return TryPush(record, score);
        }
    }

    private static bool TryRemoveLast(List<BigInteger> record)
    {
        record.RemoveAt(record.Count - 1);
        return true;
    }

    // A score is an intermediate calculation, so it must fit an int too.
    private static bool TryPush(List<BigInteger> record, BigInteger score)
    {
        if (!IsWithinIntRange(score))
        {
            return false;
        }

        record.Add(score);
        return true;
    }

    private static bool IsWithinIntRange(BigInteger value) => value >= int.MinValue && value <= int.MaxValue;
}
