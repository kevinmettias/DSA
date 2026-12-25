using DSAExperimentation.Algorithms.Geometry;
using DSAExperimentation.Domain.Devices.Compass;
using DSAExperimentation.Learning.Concepts;
using DSAExperimentation.Learning.Model;
using DSAExperimentation.Products.Sequences.Aggregates;
using DSAExperimentation.Products.Sequences.Arrays;
using DSAExperimentation.Products.Sequences.Circular;
using DSAExperimentation.Products.Sequences.Linked;
using DSAExperimentation.Products.Sequences.Sampling;
using DSAExperimentation.Products.Sequences.Scans;
using DSAExperimentation.Products.Sequences.Searching;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Paths;
using DSAExperimentation.Relations.Graphs.Grids;
using DSAExperimentation.Relations.Maps;
using DSAExperimentation.Relations.Maps.Alphabets;
using DSAExperimentation.Transformations.Sorting;
using DSAExperimentation.Values.Numbers.Integers;
using DSAExperimentation.Values.Numbers.Integers.Binomials;
using DSAExperimentation.Values.Numbers.Integers.PrimeNumbers;
using BinarySearchAlgorithm = DSAExperimentation.Products.Sequences.Searching.BinarySearch;

namespace DSAExperimentation.Learning.Relationships;

// The implementation types that realize the direct-computation concepts, each named with the
// library or domain type whose operation the concept describes.
internal static class ComputationImplementations
{
    internal static IReadOnlyList<Relationship> All { get; } =
    [
        Relationship.Implements(
            typeof(BinarySearchAlgorithm),
            typeof(BisectionSearch),
            "DSAExperimentation/Products/Sequences/Searching/BinarySearch.cs"),
        Relationship.Implements(
            typeof(PrimeSieve),
            typeof(BoundedIntegerArithmetic),
            "DSAExperimentation/Values/Numbers/Integers/PrimeNumbers/PrimeSieve.cs"),
        Relationship.Implements(
            typeof(GreatestCommonDivisor),
            typeof(BoundedIntegerArithmetic),
            "DSAExperimentation/Values/Numbers/Integers/GreatestCommonDivisor.cs"),
        Relationship.Implements(
            typeof(FactorialTable<>),
            typeof(BoundedIntegerArithmetic),
            "DSAExperimentation/Values/Numbers/Integers/Binomials/FactorialTable.cs"),
        Relationship.Implements(
            typeof(LetterSet<,>),
            typeof(CharacterSequenceScanning),
            "DSAExperimentation/Relations/Maps/Alphabets/LetterSet.cs"),
        Relationship.Implements(
            typeof(MergeSort),
            typeof(ComparisonSorting),
            "DSAExperimentation/Transformations/Sorting/MergeSort.cs"),
        Relationship.Implements(
            typeof(ConvexHull),
            typeof(GeometricComputation),
            "DSAExperimentation/Algorithms/Geometry/ConvexHull.cs"),
        Relationship.Implements(
            typeof(Grid),
            typeof(GridTraversal),
            "DSAExperimentation/Relations/Graphs/Grids/Grid.cs"),
        Relationship.Implements(
            typeof(HashMap<,>),
            typeof(HashBackedLookup),
            "DSAExperimentation/Relations/Maps/HashMap.cs"),
        Relationship.Implements(
            typeof(Set<>),
            typeof(HashBackedLookup),
            "DSAExperimentation/Relations/Maps/Set.cs"),
        Relationship.Implements(
            typeof(ExceptSelf),
            typeof(LinearSequenceScan),
            "DSAExperimentation/Products/Sequences/Scans/ExceptSelf.cs"),
        Relationship.Implements(
            typeof(LinkedNode<,>),
            typeof(LinkedListTraversal),
            "DSAExperimentation/Products/Sequences/Linked/LinkedNode.cs"),
        Relationship.Implements(
            typeof(LinkedSuccessors<,>),
            typeof(LinkedListTraversal),
            "DSAExperimentation/Products/Sequences/Linked/LinkedSuccessors.cs"),
        Relationship.Implements(
            typeof(DoublyLinkedPredecessors<>),
            typeof(LinkedListTraversal),
            "DSAExperimentation/Products/Sequences/Linked/DoublyLinkedPredecessors.cs"),
        Relationship.Implements(
            typeof(RandomPointerSuccessors<>),
            typeof(LinkedListTraversal),
            "DSAExperimentation/Products/Sequences/Linked/RandomPointerSuccessors.cs"),
        Relationship.Implements(
            typeof(HashMap<,>),
            typeof(PairCancellation),
            "DSAExperimentation/Relations/Maps/HashMap.cs"),
        Relationship.Implements(
            typeof(PrefixSums<,>),
            typeof(PrefixAccumulation),
            "DSAExperimentation/Products/Sequences/Aggregates/PrefixSums.cs"),
        Relationship.Implements(
            typeof(AliasSampler),
            typeof(RandomizedSampling),
            "DSAExperimentation/Products/Sequences/Sampling/AliasSampler.cs"),
        Relationship.Implements(
            typeof(PrefixSumSampler),
            typeof(RandomizedSampling),
            "DSAExperimentation/Products/Sequences/Sampling/PrefixSumSampler.cs"),
        Relationship.Implements(
            typeof(MergeSort),
            typeof(SortedGreedySelection),
            "DSAExperimentation/Transformations/Sorting/MergeSort.cs"),
        Relationship.Implements(
            typeof(MergeSort),
            typeof(SortedTwoPointer),
            "DSAExperimentation/Transformations/Sorting/MergeSort.cs"),
        Relationship.Implements(
            typeof(DSAExperimentation.Products.Sequences.Deques.Stacks.Stack<>),
            typeof(StackCollisionResolution),
            "DSAExperimentation/Products/Sequences/Deques/Stacks/Stack.cs"),
        Relationship.ImplementsDomain(
            typeof(CompassRules),
            typeof(StateMachineSimulation),
            "DSAExperimentation/Domain/Devices/Compass/CompassRules.cs"),
        Relationship.Implements(
            typeof(CircularBuffer<,>),
            typeof(StatefulDataStructure),
            "DSAExperimentation/Products/Sequences/Circular/CircularBuffer.cs"),
        Relationship.Implements(
            typeof(HashMap<,>),
            typeof(StatefulDataStructure),
            "DSAExperimentation/Relations/Maps/HashMap.cs"),
        Relationship.Implements(
            typeof(DynamicArray<>),
            typeof(SuffixExtremumGreedy),
            "DSAExperimentation/Products/Sequences/Arrays/DynamicArray.cs"),
        Relationship.Implements(
            typeof(AllRootToLeafPaths),
            typeof(TreePathTraversal),
            "DSAExperimentation/Relations/Graphs/Acyclic/Forests/Trees/Paths/AllRootToLeafPaths.cs"),
        Relationship.Implements(
            typeof(DynamicArray<>),
            typeof(TwoLargestBoundGain),
            "DSAExperimentation/Products/Sequences/Arrays/DynamicArray.cs"),
    ];
}
