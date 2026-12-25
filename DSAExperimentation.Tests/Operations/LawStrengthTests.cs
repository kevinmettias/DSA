using System.Numerics;
using DSAExperimentation.Algorithms.Sequences.Scans;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Binary.Segment;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Forests;
using DSAExperimentation.DataStructures.Sequences.Aggregates;
using DSAExperimentation.Domain.Mathematics.Algebra.Monoids;
using DSAExperimentation.Domain.Mathematics.Algebra.Monoids.Groups;
using DSAExperimentation.Domain.Mathematics.Algebra.Semirings;
using DSAExperimentation.Domain.Mathematics.Category;
using DSAExperimentation.Domain.Mathematics.Measure;
using DSAExperimentation.Operations.Monoids;
using DSAExperimentation.Operations.Semirings;
using DSAExperimentation.Tests.Operations.Fixtures;

namespace DSAExperimentation.Tests.Operations;

// How strong a law each structure asks for, tried and not read off a comment: with a witness that has the operations
// alone, one whose laws hold up to rounding, and one whose laws are exact. Making the closed type checks the same
// constraints the compiler does, so a refusal here is code that does not compile. A structure that keeps a result by
// subtracting, or that draws a yes or no from comparing two results, has to refuse the rounding one: with doubles it
// would build, run, and be wrong.
public sealed class LawStrengthTests
{
    public enum Strength
    {
        Operations,
        Rounded,
        Exact,
    }

    public static TheoryData<Type, Strength> Structures =>
        new()
        {
            { typeof(FoldedRange<,>), Strength.Operations },
            { typeof(SegmentTree<,>), Strength.Rounded },
            { typeof(BottomUpSegmentTree<,>), Strength.Rounded },
            { typeof(ScanWindow<,>), Strength.Exact },
            { typeof(TwoStackWindow<,>), Strength.Exact },
            { typeof(PointAddArray<,>), Strength.Exact },
            { typeof(SqrtBlocks<,>), Strength.Exact },
            { typeof(PrefixSums<,>), Strength.Exact },
            { typeof(FenwickTree<,>), Strength.Exact },
            { typeof(RangeFenwickTree<,>), Strength.Exact },
            { typeof(PrefixFenwickTree<,>), Strength.Exact },
            { typeof(IMarkovChain<,>), Strength.Rounded },
            { typeof(WeightedAutomaton<,>), Strength.Rounded },
            { typeof(WeightedTransducer<,>), Strength.Exact },
        };

    public static TheoryData<Type, string, Strength> Computations =>
        new()
        {
            { typeof(Scan), nameof(Scan.Inclusive), Strength.Rounded },
            { typeof(Scan), nameof(Scan.Exclusive), Strength.Rounded },
            { typeof(Scan), nameof(Scan.ExclusiveFromRight), Strength.Rounded },
            { typeof(ExceptSelf), nameof(ExceptSelf.Combine), Strength.Rounded },
        };

    // Structures and witnesses with no operation to pass in: the constraint on the number type is all they can say.
    public static TheoryData<Type> ForIntegersAlone =>
        new()
        {
            typeof(Addition<>),
            typeof(Multiplication<>),
            typeof(PlusTimes<>),
            typeof(MinPlus<>),
            typeof(CheckedMinPlus<>),
            typeof(RangeAddSumOperation<>),
            typeof(SumFenwickTree<>),
            typeof(SumRangeFenwickTree<>),
            typeof(LazySumSegmentTree<>),
            typeof(DifferenceTrees<,>),
        };

    [Theory]
    [MemberData(nameof(Structures))]
    public void AStructure_AcceptsTheStrengthItNeedsAndNoWeaker(Type structure, Strength needed) =>
        AssertAcceptsFrom(needed, witness => structure.MakeGenericType(Arguments(structure.GetGenericArguments(), witness)));

    [Theory]
    [MemberData(nameof(Computations))]
    public void AComputation_AcceptsTheStrengthItNeedsAndNoWeaker(Type type, string name, Strength needed)
    {
        var method = type.GetMethod(name)!;

        AssertAcceptsFrom(needed, witness => method.MakeGenericMethod(Arguments(method.GetGenericArguments(), witness)));
    }

    [Theory]
    [MemberData(nameof(ForIntegersAlone))]
    public void ATypeWithNoOperationToPassIn_TakesIntegersAlone(Type type) =>
        Assert.Contains(
            type.GetGenericArguments()[0].GetGenericParameterConstraints(),
            constraint => constraint.IsGenericType && constraint.GetGenericTypeDefinition() == typeof(IBinaryInteger<>));

    // The weakest witness must have no more than it claims, or the table above would prove nothing.
    [Fact]
    public void Combine_OfTheWitnessWithOperationsAlone_IsNotAssociative()
    {
        Assert.Equal(10, StoppingSum.Combine(StoppingSum.Combine(90, 90), -90));
        Assert.Equal(90, StoppingSum.Combine(90, StoppingSum.Combine(90, -90)));
    }

    // With operations alone the answer is the one from the left, and the range that is asked for decides it.
    [Fact]
    public void Query_WithOperationsAlone_CombinesFromTheLeft()
    {
        FoldedRange<long, StoppingSum> range = new([90, 90, -90]);

        Assert.Equal(10, range.Query(0, 2));
        Assert.Equal(0, range.Query(1, 2));
    }

    private static void AssertAcceptsFrom(Strength needed, Action<Type> close)
    {
        foreach (var strength in Enum.GetValues<Strength>())
        {
            var refusals = WitnessesOf(strength).Select(witness => Record.Exception(() => close(witness))).ToList();

            if (strength >= needed)
            {
                Assert.Contains(null, refusals);
            }
            else
            {
                Assert.All(refusals, refusal => Assert.IsType<ArgumentException>(refusal));
            }
        }
    }

    // One witness for the structures over one operation and one for those over two. A structure takes the one it can use.
    private static Type[] WitnessesOf(Strength strength) => strength switch
    {
        Strength.Operations => [typeof(StoppingSum)],
        Strength.Rounded => [typeof(FloatingAddition<double>), typeof(FloatingPlusTimes<double>)],
        _ => [typeof(Addition<long>), typeof(PlusTimes<long>)],
    };

    // The parameter constrained to an algebra takes the witness, and any other the witness's own values.
    private static Type[] Arguments(Type[] parameters, Type witness)
    {
        var element = witness.GetInterfaces().First(IsAlgebra).GetGenericArguments()[0];

        return [.. parameters.Select(parameter => parameter.GetGenericParameterConstraints().Any(IsAlgebra) ? witness : element)];
    }

    private static bool IsAlgebra(Type type) =>
        type.IsGenericType && type.GetInterfaces().Prepend(type).Any(contract =>
            contract.IsGenericType && (contract.GetGenericTypeDefinition() == typeof(IMagma<>) || contract.GetGenericTypeDefinition() == typeof(ISemiringOperations<>)));
}
