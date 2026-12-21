namespace DSAExperimentation.Tests.Architecture;

// ARCHITECTURE.md section 17.5's one source per fact: every arm, the baseline among them, reads a
// value the library or the LeetCode tier's root states rather than declaring its own copy, and so
// does the benchmark harness that measures it.
// LibraryValueCopies says what counts as a copy, and LibraryValueCopiesTests pins that down.
public sealed partial class SharedValueCopyTests
{
    // Keyed by the copy's full name: a constant that repeats a shared value but means something else.
    private static readonly Dictionary<string, string> AllowedCopies = new(StringComparer.Ordinal)
    {
        ["DSAExperimentation.LeetCode.Solutions.FancySequence.FancySequenceSolution.IdentityAddend"] =
            "The addend of LC 1622's identity map, x to 1x + 0: the additive identity, not the gcd's.",
        ["DSAExperimentation.LeetCode.Solutions.ValidSquare.ValidSquareSolution.FourthSideIndex"] =
            "The fourth side's place among the sorted distances, not how many sides a polygon needs.",
        ["DSAExperimentation.LeetCode.Solutions.TransposeMatrix.TransposeMatrixSolution.BlockSize"] =
            "The side of a tile the cache-blocked transpose copies at once, not the bits in an integer.",
        ["DSAExperimentation.LeetCode.Solutions.AvailableCapturesForRook.AvailableCapturesForRookSolution.Empty"] =
            "An empty square in LC 999's chessboard notation, not Sudoku's empty cell.",
        ["DSAExperimentation.LeetCode.Solutions.CreateGridWithExactlyKPathsI.CreateGridWithExactlyKPathsISolution.FreeCell"] =
            "An open cell in the grid LC 3934's answer draws, not Sudoku's empty cell.",
        ["DSAExperimentation.LeetCode.Solutions.CreateGridWithExactlyKPathsI.CreateGridWithExactlyKPathsISolution.DoubleChainSide"] =
            "How many cells a doubled chain's side spans, not how many sides a polygon needs.",
        ["DSAExperimentation.LeetCode.Solutions.CheckIfAStringContainsAllBinaryCodesOfSizeK.CheckIfAStringContainsAllBinaryCodesOfSizeKSolution.Zero"] =
            "A binary string's 0 bit, which LC 1461 writes with the same glyph as the decimal digit.",
        ["DSAExperimentation.LeetCode.Solutions.EscapeALargeMaze.EscapeALargeMazeBoard.Size"] =
            "The side of LC 1036's board, 10^6 squares, not the parts a whole holds in parts per million.",
        ["DSAExperimentation.LeetCode.Solutions.FindPositiveIntegerSolutionForAGivenEquation.SearchRange.Bound"] =
            "LC 1237's largest x and y, not the parts a whole holds per mille.",
        ["DSAExperimentation.LeetCode.Solutions.Finding3DigitEvenNumbers.Finding3DigitEvenNumbersSolution.HundredsPlace"] =
            "The value of a three-digit number's hundreds place, not the parts a whole holds per cent.",
        ["DSAExperimentation.LeetCode.Solutions.MaximumPrimeDifference.MaximumPrimeDifferenceSolution.MaxValue"] =
            "LC 3115's largest value of nums[i], which bounds its sieve, not the parts a whole holds per cent.",
        ["DSAExperimentation.LeetCode.Solutions.CountNumberOfRectanglesContainingEachPoint.CountNumberOfRectanglesContainingEachPointPromise.MostHeight"] =
            "LC 2250's tallest rectangle or point, the bound its promise checks, not the parts a whole holds per cent.",
        ["DSAExperimentation.LeetCode.Solutions.CombinationSumIV.CombinationSumIVPromise.LargestNumber"] =
            "LC 377's largest nums[i], the bound its promise checks, not the parts a whole holds per mille.",
        ["DSAExperimentation.LeetCode.Solutions.CombinationSumIV.CombinationSumIVPromise.LargestTarget"] =
            "LC 377's largest target, the bound its promise checks, not the parts a whole holds per mille.",
        ["DSAExperimentation.LeetCode.Solutions.DecodeWays.DecodeWaysPromise.LongestDigits"] =
            "LC 91's longest digit string, the bound its promise checks, not a calendar century's span nor the parts a whole holds per cent.",
        ["DSAExperimentation.LeetCode.Solutions.DistinctSubsequences.DistinctSubsequencesPromise.LongestText"] =
            "LC 115's longest source or target, the bound its promise checks, not the parts a whole holds per mille.",
        ["DSAExperimentation.LeetCode.Solutions.BestTimeToBuyAndSellStockWithTransactionFee.BestTimeToBuyAndSellStockWithTransactionFeeReach.LargestFee"] =
            "The largest fee whose cases every strategy of LC 714 finishes in time, its reach, not the parts a whole holds per cent.",
        ["DSAExperimentation.LeetCode.Solutions.KthSmallestInLexicographicalOrder.KthSmallestInLexicographicalOrderReach.LargestUpperBound"] =
            "The largest n whose cases every strategy of LC 440 finishes in time, its reach, not the parts a whole holds per myriad nor a millisecond's ticks.",
        ["DSAExperimentation.LeetCode.Solutions.MinimumOneBitOperationsToMakeIntegersZero.MinimumOneBitOperationsToMakeIntegersZeroReach.LargestTarget"] =
            "The largest n whose cases every strategy of LC 1611 finishes in time, its reach, not the parts a whole holds per million.",
        ["DSAExperimentation.LeetCode.Solutions.PrisonCellsAfterNDays.PrisonCellsAfterNDaysReach.LargestDayCount"] =
            "The most days whose cases every strategy of LC 957 finishes in time, its reach, not the parts a whole holds per million.",
        ["DSAExperimentation.LeetCode.Solutions.NimGame.NimGameReach.LargestStoneCount"] =
            "The most stones whose cases every strategy of LC 292 finishes in time, its reach, not the parts a whole holds per mille.",
        ["DSAExperimentation.LeetCode.Solutions.NthMagicalNumber.NthMagicalNumberReach.LargestRank"] =
            "The largest n whose cases every strategy of LC 878 finishes in time, its reach, not the parts a whole holds per mille.",
        ["DSAExperimentation.LeetCode.Solutions.NumberOfDigitOne.NumberOfDigitOneReach.LargestUpperBound"] =
            "The largest n whose cases every strategy of LC 233 finishes in time, its reach, not a second's ticks.",
        ["DSAExperimentation.LeetCode.Solutions.FindTheNumberOfPossibleWaysForAnEvent.FindTheNumberOfPossibleWaysForAnEventReach.LargestAssignmentCount"] =
            "The most stage assignments whose cases every strategy of LC 3317 finishes in time, its reach, not the parts a whole holds per million.",
        ["DSAExperimentation.LeetCode.Solutions.CatAndMouseII.CatAndMouseIISolution.TurnLimit"] =
            "LC 1728's 1,000 turns, after which the cat wins, not the parts a whole holds per mille.",
        ["DSAExperimentation.LeetCode.Solutions.DecodeWays.DecodeWaysSolution.TwoDigitGroupLength"] =
            "How many decimal digits LC 91's two-digit code spans, not how many binary digits there are.",
        ["DSAExperimentation.LeetCode.Solutions.DecodeWaysII.DecodeWaysIIRecurrence.StarThenSmallDigitWays"] =
            "The codes LC 639's '*x' stands for while x is at most 6, 1x and 2x, not how many binary digits there are.",
        ["DSAExperimentation.LeetCode.Solutions.LeastOperatorsToExpressNumber.LeastOperatorsToExpressNumberSolution.UnitsDigitWeight"] =
            "The operators LC 964 spends on a units digit, x / x, not how many binary digits there are.",
        ["DSAExperimentation.LeetCode.Solutions.LongestCommonSubpath.LongestCommonSubpathSolution.BinarySearchMidpointDivisor"] =
            "The halving a binary search makes, not how many binary digits there are.",
        ["DSAExperimentation.LeetCode.Solutions.NumberOfStepsToReduceANumberInBinaryRepresentationToOne.NumberOfStepsToReduceANumberInBinaryRepresentationToOneSolution.StepsForOddDigit"] =
            "The two steps LC 1404 takes on an odd number, add one then halve, not how many binary digits there are.",
        ["DSAExperimentation.LeetCode.Solutions.NumberOfWaysToReorderArrayToGetSameBST.NumberOfWaysToReorderArrayToGetSameBSTSolution.BinaryChildCount"] =
            "The children a binary tree's node has, not how many binary digits there are.",
        ["DSAExperimentation.LeetCode.Solutions.QueriesOnAPermutationWithKey.QueriesOnAPermutationWithKeyConstants.FirstPermutationValue"] =
            "The first value of LC 1409's list P = [1..m], not a permutation's sign.",
        ["DSAExperimentation.LeetCode.Solutions.StringTransformation.StringTransformationSolution.EvenExponentSign"] =
            "(-1)^k for even k, a residue in LC 2851's closed form, not a permutation's sign.",
        ["DSAExperimentation.LeetCode.Solutions.LinkedListCycleII.LinkedListCycleIISolution.NoCycle"] =
            "LC 142's answer for a list with no cycle, not a permutation's sign.",
        ["DSAExperimentation.Benchmarks.Fixtures.MinimumWeightedSubgraphWorkloads.SecondSourceId"] =
            "The node LC 2203's workload takes as its second source, not the second player of a turn order.",
        ["DSAExperimentation.Benchmarks.ProblemSolutions.CatAndMouseIIBenchmarks.Empty"] =
            "A floor cell in LC 1728's grid, not Sudoku's empty cell.",
        ["DSAExperimentation.Benchmarks.ProblemSolutions.DecodeWaysBenchmarks.PairingDigit"] =
            "The decimal digit 1, which opens LC 91's two-digit codes, not a binary one nor Sudoku's first digit.",
        ["DSAExperimentation.Benchmarks.ProblemSolutions.DigitOperationsToMakeTwoIntegersEqualBenchmarks.TwoDigitLowest"] =
            "The least two-digit number, the low end of the range LC 3377's workload spans, not how many decimal digits there are.",
        ["DSAExperimentation.Benchmarks.ProblemSolutions.HappyNumberBenchmarks.UnhappyCycleMember"] =
            "A number on the cycle every unhappy number falls into, 4 -> 16 -> ... -> 4, not a leap-year cycle.",
        ["DSAExperimentation.Benchmarks.ProblemSolutions.HouseRobberBenchmarks.MaxValue"] =
            "LC 198's largest house value, not the Gregorian calendar's 400-year cycle.",
        ["DSAExperimentation.Benchmarks.ProblemSolutions.LexicographicallySmallestGeneratedStringBenchmarks.PatternLength"] =
            "The length of LC 3474's str2 in this workload, not the Gregorian calendar's 400-year cycle.",
        ["DSAExperimentation.Benchmarks.ProblemSolutions.MaximumPartitionFactorBenchmarks.GridWidth"] =
            "How many points a row of LC 3710's workload grid holds, not the bits in an integer.",
        ["DSAExperimentation.Benchmarks.ProblemSolutions.MinimumOperationsToEqualizeSubarraysBenchmarks.MaxMultiplesPerElement"] =
            "How many multiples of k LC 3762's workload draws an element from, not the parts a whole holds per mille.",
        ["DSAExperimentation.Benchmarks.ProblemSolutions.SmallestKLengthSubsequenceWithOccurrencesOfALetterBenchmarks.Letter"] =
            "The letter LC 2030's workload must repeat, chosen as 'a', not the alphabet's first letter.",
        ["DSAExperimentation.Benchmarks.ProblemSolutions.WordSearchIIBenchmarks.BoardSize"] =
            "The side of LC 212's letter board in this workload, not a chessboard's.",
        ["DSAExperimentation.LeetCode.Solutions.NumberOfWaysToReconstructATree.NumberOfWaysToReconstructATreeSolution.NoTree"] =
            "LC 1719's answer when no tree produces the relation, not a labeled transition tree's root state.",
        ["DSAExperimentation.LeetCode.Solutions.ReachableNodesWithRestrictions.ReachableNodesWithRestrictionsSolution.Root"] =
            "LC 2368's node 0, the start of its walk, not a labeled transition tree's root state.",
    };

    // The solutions' constants, and those of the benchmark harness that measures them.
    private static readonly Lazy<IReadOnlyList<LibraryValueCopies.Copy>> Copies =
        new(() =>
        [
            .. LibraryValueCopies.In(
                RepositoryCompilation.Framework,
                RepositoryCompilation.Conventions,
                RepositoryCompilation.Solutions),
            .. LibraryValueCopies.InHarness(
                RepositoryCompilation.Framework,
                RepositoryCompilation.Conventions,
                RepositoryCompilation.Benchmarks),
        ]);

    [Fact]
    public void ProblemConstants_CopyNoSharedValue()
    {
        var offences = Copies.Value
            .Where(copy => !AllowedCopies.ContainsKey(copy.Name))
            .Select(copy => $"{copy.Name} repeats {copy.Source}; read it from there (ARCHITECTURE.md 17.5).")
            .ToList();

        Assert.True(offences.Count == 0, string.Join(Environment.NewLine, offences));
    }

    // The grid's steps are one fact too: a solution reads GridDirections' tables rather than writing
    // their steps out as literal pairs (LatticeTableCopies).
    [Fact]
    public void SolutionCollections_RestateNoGridTable()
    {
        var offences = LatticeTableCopies.In(RepositoryCompilation.Solutions)
            .Select(copy => $"{copy.Location} writes GridDirections.{copy.Table}'s steps; read the table (ARCHITECTURE.md 17.5).")
            .ToList();

        Assert.True(offences.Count == 0, string.Join(Environment.NewLine, offences));
    }

    // An entry whose copy has gone would otherwise sit in the list excusing nothing.
    [Fact]
    public void AllowedCopies_AreAllStillCopies()
        => Assert.DoesNotContain(AllowedCopies.Keys, name => !Copies.Value.Any(copy => copy.Name == name));
}
