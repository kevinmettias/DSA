using System.Numerics;
using System.Reflection;
using DSAExperimentation.Operations.Aggregation;
using DSAExperimentation.Operations.Monoids.Groups;
using DSAExperimentation.Operations.Monoids;
using DSAExperimentation.Operations.Semirings.Rings.Polynomials;
using DSAExperimentation.Operations.Semirings;
using DSAExperimentation.Products.Sequences.Aggregates;
using DSAExperimentation.Products.Sequences.Scans;
using DSAExperimentation.Recursion.Recurrences;
using DSAExperimentation.Relations.Graphs.Acyclic.Folding.PathSums;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Fenwick;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Folding;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Segment;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Terms.Arithmetic;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Metrics;
using DSAExperimentation.Relations.Graphs.Automata;
using DSAExperimentation.Relations.Graphs.Lines;
using DSAExperimentation.Relations.Graphs.Paths;
using DSAExperimentation.Relations.Graphs.Searching;
using DSAExperimentation.Relations.Graphs;
using DSAExperimentation.Relations.Joins.Earlier;
using DSAExperimentation.Relations.Joins.Stretches;
using DSAExperimentation.Relations.Spaces.Manifolds;
using DSAExperimentation.Tests.Operations.Fixtures;
using DSAExperimentation.Transformations.LinearMaps;
using DSAExperimentation.Transformations.LinearMaps.Fourier;
using DSAExperimentation.Transformations.RealFunctions.Smooth;
using DSAExperimentation.Transitions.Chains;
using DSAExperimentation.Values.Numbers.DualNumbers;

namespace DSAExperimentation.Tests.Operations;

// How strong a law each structure asks for, tried and not read off a comment: with a witness that has the operations
// alone, one whose laws hold up to rounding, and one whose laws are exact. Making the closed type checks the same
// constraints the compiler does, so a refusal here is code that does not compile. A structure that keeps a result by
// subtracting, or that draws a yes or no from comparing two results, has to refuse the rounding one: with doubles it
// would build, run, and be wrong.
public sealed partial class LawStrengthTests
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
            { typeof(ScanWindow<,>), Strength.Operations },
            { typeof(TwoStackWindow<,>), Strength.Rounded },
            // These two subtract nothing. They need an operation that commutes, and that contract has no rounded form yet.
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
            { typeof(Scan), nameof(Scan.Total), Strength.Operations },
            { typeof(Scan), nameof(Scan.Inclusive), Strength.Rounded },
            { typeof(Scan), nameof(Scan.Exclusive), Strength.Rounded },
            { typeof(Scan), nameof(Scan.ExclusiveFromRight), Strength.Rounded },
            { typeof(ExceptSelf), nameof(ExceptSelf.Combine), Strength.Rounded },
            { typeof(HornerRule), nameof(HornerRule.Evaluate), Strength.Rounded },
        };

    // The others that accept less than an exact law. They take a graph or a table beside the algebra, or an algebra that
    // chooses, so they are not closed over the witnesses here, and the strength is read off the constraint.
    private static readonly Dictionary<string, Strength> ReadOffTheConstraint = new()
    {
        [typeof(SegmentTree<,,,>).Name] = Strength.Rounded,
        [$"{nameof(SegmentTreeBuild)}.{nameof(SegmentTreeBuild.Fill)}"] = Strength.Rounded,
        [$"{nameof(RepeatedCombination)}.{nameof(RepeatedCombination.Of)}"] = Strength.Rounded,
        [$"{nameof(MatrixProduct)}.{nameof(MatrixProduct.Of)}"] = Strength.Rounded,
        [$"{nameof(Convolution)}.{nameof(Convolution.Of)}"] = Strength.Rounded,
        [$"{nameof(MarkovChains)}.{nameof(MarkovChains.Step)}"] = Strength.Rounded,
        [$"{nameof(MarkovChains)}.{nameof(MarkovChains.After)}"] = Strength.Rounded,
        [$"{nameof(MarkovChains)}.{nameof(MarkovChains.Stationary)}"] = Strength.Rounded,
        [$"{nameof(MarkovChains)}.{nameof(MarkovChains.AbsorptionProbability)}"] = Strength.Rounded,

        // Choosing is exact in these, and extending may round. The closure refuses an edge that improves a path when it
        // does, and the relaxation can answer that it cannot tell.
        [$"{nameof(AlgebraicPathClosure)}.{nameof(AlgebraicPathClosure.Close)}"] = Strength.Rounded,
        [$"{nameof(SemiringPathSearch)}.{nameof(SemiringPathSearch.FromSource)}"] = Strength.Rounded,
        [$"{nameof(SemiringPathSearch)}.{nameof(SemiringPathSearch.FromSourceByKey)}"] = Strength.Rounded,
        [$"{nameof(SemiringRelaxation)}.{nameof(SemiringRelaxation.FromSource)}"] = Strength.Rounded,
        [$"{nameof(TropicalPolynomial)}.{nameof(TropicalPolynomial.EvaluatePolynomial)}"] = Strength.Rounded,
        [typeof(SemiringOrder<,>).Name] = Strength.Rounded,
        [typeof(LexicographicProduct<,,,>).Name] = Strength.Rounded,

        // A rewriter asks its numbers how nearly each law holds and refuses the rules that do not hold nearly enough.
        [typeof(ArithmeticRewriter<,>).Name] = Strength.Rounded,
        [$"{nameof(ArithmeticRules)}.{nameof(ArithmeticRules.KeptBy)}"] = Strength.Rounded,
        [typeof(Evaluation<,>).Name] = Strength.Operations,
        [$"{nameof(StackProgram)}.{nameof(StackProgram.Run)}"] = Strength.Operations,

        // A derivative is worked out by the rules of arithmetic, which hold for rounded numbers up to their error.
        [typeof(DualNumber<>).Name] = Strength.Rounded,
        [typeof(ISmoothNumber<>).Name] = Strength.Rounded,
        [typeof(MetricAtPoint<>).Name] = Strength.Rounded,
        [$"{nameof(ISmoothFunction)}.{nameof(ISmoothFunction.At)}"] = Strength.Rounded,
        [$"{nameof(IRiemannianMetric)}.{nameof(IRiemannianMetric.Component)}"] = Strength.Rounded,

        // Every transform adds and multiplies its samples, and is as exact as they are.
        [typeof(EightPointTransform<,>).Name] = Strength.Operations,
        [typeof(FourierByDefinition<,>).Name] = Strength.Operations,
        [typeof(FourierPair<,,>).Name] = Strength.Operations,
        [typeof(HalvingInPlace<,>).Name] = Strength.Operations,
        [typeof(SixteenPointTransform<,>).Name] = Strength.Operations,
        [typeof(SplitTransform<,,,>).Name] = Strength.Operations,
        [typeof(TwoPointTransform<,>).Name] = Strength.Operations,

        // A sum over walks, paths or stretches adds and extends in one fixed order, and is as exact as its values are.
        [typeof(PathSumAlgebra<,,,>).Name] = Strength.Operations,
        [typeof(DownwardPathSumAlgebra<,,,>).Name] = Strength.Operations,
        [typeof(LeafPathSumAlgebra<,,,>).Name] = Strength.Operations,
        [typeof(PerfectPathSums<,,,,>).Name] = Strength.Operations,
        [typeof(JoinedArms<,,,>).Name] = Strength.Operations,
        [typeof(Arms<,>).Name] = Strength.Operations,
        [typeof(OnlyEnd<,,>).Name] = Strength.Operations,
        [typeof(FreeSteps<,>).Name] = Strength.Operations,
        [typeof(WalkSumRecurrence<,,,,,>).Name] = Strength.Operations,
        [typeof(StretchSum<,,,,,,>).Name] = Strength.Operations,
        [typeof(OneEach<,>).Name] = Strength.Operations,
        [typeof(ListedPositions<,,>).Name] = Strength.Operations,
        [typeof(SummedPositions<,,,>).Name] = Strength.Operations,
        [$"{nameof(LineWalks)}.{nameof(LineWalks.To)}"] = Strength.Operations,
        [$"{nameof(LineWalks)}.{nameof(LineWalks.ToByList)}"] = Strength.Operations,
        [$"{nameof(ShortStepWalks)}.{nameof(ShortStepWalks.ReachingTwo)}"] = Strength.Operations,
        [$"{nameof(ShortStepWalks)}.{nameof(ShortStepWalks.ReachingThree)}"] = Strength.Operations,
        [$"{nameof(StretchesInTrees)}.{nameof(StretchesInTrees.Below)}"] = Strength.Operations,

        // What a program wrote out does the operations of the general computation in the same order.
        [$"{nameof(BinaryPathSum)}.{nameof(BinaryPathSum.Downward)}"] = Strength.Operations,
        [$"{nameof(BinaryPathSum)}.{nameof(BinaryPathSum.ToLeaves)}"] = Strength.Operations,
        [$"{nameof(BinaryPathSum)}.{nameof(BinaryPathSum.Anywhere)}"] = Strength.Rounded,

        [typeof(SemiringProduct<,>).Name] = Strength.Operations,
        [typeof(TensorWeights<,,,>).Name] = Strength.Operations,
        [typeof(UnitEdges<,,>).Name] = Strength.Operations,
        [typeof(UnitWeights<,,,>).Name] = Strength.Operations,
        [$"{nameof(WeightedComposition)}.{nameof(WeightedComposition.From)}"] = Strength.Rounded,
        [$"{nameof(WeightedComposition)}.{nameof(WeightedComposition.AddFrom)}"] = Strength.Rounded,
        [$"{nameof(WeightedComposition)}.{nameof(WeightedComposition.Ways)}"] = Strength.Operations,
        [$"{nameof(IStepDirection)}.{nameof(IStepDirection.Gather)}"] = Strength.Operations,
        [$"{nameof(AlongEdges)}.{nameof(AlongEdges.Spread)}"] = Strength.Operations,
        [$"{typeof(WeightedStep<>).Name}.{nameof(WeightedStep<AlongEdges>.Into)}"] = Strength.Operations,
        [$"{typeof(WeightedStep<>).Name}.{nameof(WeightedStep<AlongEdges>.AddInto)}"] = Strength.Operations,
        [$"{typeof(WeightedStep<>).Name}.{nameof(WeightedStep<AlongEdges>.Of)}"] = Strength.Operations,
        [$"{typeof(WeightedStep<>).Name}.{nameof(WeightedStep<AlongEdges>.IntoEveryPair)}"] = Strength.Operations,
        [$"{typeof(WeightedStep<>).Name}.{nameof(WeightedStep<AlongEdges>.AddIntoEveryPair)}"] = Strength.Operations,
        [$"{typeof(WeightedStep<>).Name}.{nameof(WeightedStep<AlongEdges>.OfEveryPair)}"] = Strength.Operations,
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
        var method = type.GetMethod(name);
        Assert.NotNull(method);

        AssertAcceptsFrom(needed, witness => method.MakeGenericMethod(Arguments(method.GetGenericArguments(), witness)));
    }

    [Theory]
    [MemberData(nameof(ForIntegersAlone))]
    public void ATypeWithNoOperationToPassIn_TakesIntegersAlone(Type type) =>
        Assert.Contains(
            type.GetGenericArguments()[0].GetGenericParameterConstraints(),
            constraint => constraint.IsGenericType && constraint.GetGenericTypeDefinition() == typeof(IBinaryInteger<>));

    // Accepting less than an exact law is a decision, so whatever does it is named above. One that asks for an exact law
    // needs no entry, because it cannot be given a witness that is too weak.
    [Fact]
    public void EveryTypeAndMethod_ThatAcceptsLessThanAnExactLaw_IsListed()
    {
        var listed = ReadOffTheConstraint
            .Concat(Structures.Select(row => KeyValuePair.Create(((Type)row[0]).Name, (Strength)row[1])))
            .Concat(Computations.Select(row => KeyValuePair.Create($"{((Type)row[0]).Name}.{row[1]}", (Strength)row[2])))
            .Where(entry => entry.Value != Strength.Exact)
            .Distinct()
            .ToList();
        var accepting = AcceptingLessThanAnExactLaw().Distinct().ToList();

        Assert.True(
            listed.ToHashSet().SetEquals(accepting),
            $"Not listed:\n{Lines(accepting.Except(listed))}\nListed for nothing:\n{Lines(listed.Except(accepting))}");
    }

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

    private static IEnumerable<KeyValuePair<string, Strength>> AcceptingLessThanAnExactLaw()
    {
        const BindingFlags declared = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Instance | BindingFlags.DeclaredOnly;

        foreach (var type in typeof(IMagma<>).Assembly.GetTypes().Where(type => !type.IsNestedPrivate && !type.Name.Contains('<')))
        {
            if (WeakestAlgebraOf(type.GetGenericArguments()) is { } ofType and not Strength.Exact)
            {
                yield return KeyValuePair.Create(type.Name, ofType);
            }

            foreach (var method in type.GetMethods(declared)
                .Where(method => !method.IsPrivate && !method.Name.Contains('<') && !KeepsAPromise(type, method)))
            {
                if (WeakestAlgebraOf(method.GetGenericArguments()) is { } ofMethod and not Strength.Exact)
                {
                    yield return KeyValuePair.Create($"{type.Name}.{method.Name}", ofMethod);
                }
            }
        }
    }

    // A method that a contract of the type promises accepts what the contract says and has no say in it. The contract is
    // listed in its place.
    private static bool KeepsAPromise(Type type, MethodInfo method) => type.GetInterfaces()
        .SelectMany(contract => contract.GetMethods())
        .Any(promised => promised.Name == method.Name
            && promised.GetGenericArguments().Length == method.GetGenericArguments().Length);

    // The least any parameter that stands for an algebra asks for, or nothing where no parameter does.
    private static Strength? WeakestAlgebraOf(Type[] parameters) => parameters
        .Where(parameter => parameter.IsGenericParameter)
        .Select(parameter => parameter.GetGenericParameterConstraints().Where(IsAlgebra).Select(StrengthOf).ToList())
        .Where(strengths => strengths.Count > 0)
        .Min(strengths => (Strength?)strengths.Max());

    private static Strength StrengthOf(Type contract)
    {
        var claims = contract.GetInterfaces().Prepend(contract).Where(type => type.IsGenericType).Select(type => type.GetGenericTypeDefinition()).ToHashSet();

        if (claims.Contains(typeof(ISemigroup<>)) || claims.Contains(typeof(ISemiring<>)))
        {
            return Strength.Exact;
        }

        return claims.Contains(typeof(IRoundedMonoid<>)) || claims.Contains(typeof(IRoundedSemiring<>)) ? Strength.Rounded : Strength.Operations;
    }

    private static string Lines(IEnumerable<KeyValuePair<string, Strength>> entries) =>
        string.Join(Environment.NewLine, entries.Select(entry => $"{entry.Key}: {entry.Value}").Distinct().Order(StringComparer.Ordinal));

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

        return [.. parameters.Select(parameter => StandsForAnAlgebra(parameter) ? witness : element)];
    }

    private static bool StandsForAnAlgebra(Type parameter) => parameter.GetGenericParameterConstraints().Any(IsAlgebra);

    private static bool IsAlgebra(Type type) =>
        type.IsGenericType && type.GetInterfaces().Prepend(type).Any(contract =>
            contract.IsGenericType && (contract.GetGenericTypeDefinition() == typeof(IMagma<>) || contract.GetGenericTypeDefinition() == typeof(ISemiringOperations<>)));
}
