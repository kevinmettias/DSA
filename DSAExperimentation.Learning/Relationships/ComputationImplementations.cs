using DSAExperimentation.Domain.Mathematics.Topology;
using DSAExperimentation.Algorithms.Graphs.Dags.Trees.Paths;
using DSAExperimentation.Domain.Mathematics.Algebra.Rings;
using DSAExperimentation.Algorithms.Sequences.Sampling;
using DSAExperimentation.Algorithms.Sequences.Scans;
using DSAExperimentation.Algorithms.Sequences.Searching;
using DSAExperimentation.Algorithms.Sequences.Sorting;
using DSAExperimentation.DataStructures.Associative;
using DSAExperimentation.DataStructures.Associative.Alphabets;
using DSAExperimentation.DataStructures.Graphs.Grids;
using DSAExperimentation.DataStructures.Sequences.Aggregates;
using DSAExperimentation.DataStructures.Sequences.Arrays;
using DSAExperimentation.DataStructures.Sequences.Circular;
using DSAExperimentation.DataStructures.Sequences.Linked;
using DSAExperimentation.Domain.Devices.Compass;
using DSAExperimentation.Learning.Concepts;
using DSAExperimentation.Learning.Model;
using BinarySearchAlgorithm = DSAExperimentation.Algorithms.Sequences.Searching.BinarySearch;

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
            "DSAExperimentation/Algorithms/Sequences/Searching/BinarySearch.cs"),
        Relationship.Implements(
            typeof(PrimeSieve),
            typeof(BoundedIntegerArithmetic),
            "DSAExperimentation/Domain/Mathematics/Algebra/Rings/PrimeSieve.cs"),
        Relationship.Implements(
            typeof(GreatestCommonDivisor),
            typeof(BoundedIntegerArithmetic),
            "DSAExperimentation/Domain/Mathematics/Algebra/Rings/GreatestCommonDivisor.cs"),
        Relationship.Implements(
            typeof(FactorialTable<>),
            typeof(BoundedIntegerArithmetic),
            "DSAExperimentation/Domain/Mathematics/Algebra/Rings/FactorialTable.cs"),
        Relationship.Implements(
            typeof(LetterSet<,>),
            typeof(CharacterSequenceScanning),
            "DSAExperimentation/DataStructures/Associative/Alphabets/LetterSet.cs"),
        Relationship.Implements(
            typeof(MergeSort),
            typeof(ComparisonSorting),
            "DSAExperimentation/Algorithms/Sequences/Sorting/MergeSort.cs"),
        Relationship.Implements(
            typeof(ConvexHull),
            typeof(GeometricComputation),
            "DSAExperimentation/Domain/Mathematics/Topology/ConvexHull.cs"),
        Relationship.Implements(
            typeof(Grid),
            typeof(GridTraversal),
            "DSAExperimentation/DataStructures/Graphs/Grids/Grid.cs"),
        Relationship.Implements(
            typeof(HashMap<,>),
            typeof(HashBackedLookup),
            "DSAExperimentation/DataStructures/Associative/HashMap.cs"),
        Relationship.Implements(
            typeof(Set<>),
            typeof(HashBackedLookup),
            "DSAExperimentation/DataStructures/Associative/Set.cs"),
        Relationship.Implements(
            typeof(ExceptSelf),
            typeof(LinearSequenceScan),
            "DSAExperimentation/Algorithms/Sequences/Scans/ExceptSelf.cs"),
        Relationship.Implements(
            typeof(LinkedNode<,>),
            typeof(LinkedListTraversal),
            "DSAExperimentation/DataStructures/Sequences/Linked/LinkedNode.cs"),
        Relationship.Implements(
            typeof(LinkedSuccessors<,>),
            typeof(LinkedListTraversal),
            "DSAExperimentation/DataStructures/Sequences/Linked/LinkedSuccessors.cs"),
        Relationship.Implements(
            typeof(DoublyLinkedPredecessors<>),
            typeof(LinkedListTraversal),
            "DSAExperimentation/DataStructures/Sequences/Linked/DoublyLinkedPredecessors.cs"),
        Relationship.Implements(
            typeof(RandomPointerSuccessors<>),
            typeof(LinkedListTraversal),
            "DSAExperimentation/DataStructures/Sequences/Linked/RandomPointerSuccessors.cs"),
        Relationship.Implements(
            typeof(HashMap<,>),
            typeof(PairCancellation),
            "DSAExperimentation/DataStructures/Associative/HashMap.cs"),
        Relationship.Implements(
            typeof(PrefixSums<,>),
            typeof(PrefixAccumulation),
            "DSAExperimentation/DataStructures/Sequences/Aggregates/PrefixSums.cs"),
        Relationship.Implements(
            typeof(AliasSampler),
            typeof(RandomizedSampling),
            "DSAExperimentation/Algorithms/Sequences/Sampling/AliasSampler.cs"),
        Relationship.Implements(
            typeof(PrefixSumSampler),
            typeof(RandomizedSampling),
            "DSAExperimentation/Algorithms/Sequences/Sampling/PrefixSumSampler.cs"),
        Relationship.Implements(
            typeof(MergeSort),
            typeof(SortedGreedySelection),
            "DSAExperimentation/Algorithms/Sequences/Sorting/MergeSort.cs"),
        Relationship.Implements(
            typeof(MergeSort),
            typeof(SortedTwoPointer),
            "DSAExperimentation/Algorithms/Sequences/Sorting/MergeSort.cs"),
        Relationship.Implements(
            typeof(DSAExperimentation.DataStructures.Sequences.Deques.Stacks.Stack<>),
            typeof(StackCollisionResolution),
            "DSAExperimentation/DataStructures/Sequences/Deques/Stacks/Stack.cs"),
        Relationship.ImplementsDomain(
            typeof(CompassRules),
            typeof(StateMachineSimulation),
            "DSAExperimentation/Domain/Devices/Compass/CompassRules.cs"),
        Relationship.Implements(
            typeof(CircularBuffer<,>),
            typeof(StatefulDataStructure),
            "DSAExperimentation/DataStructures/Sequences/Circular/CircularBuffer.cs"),
        Relationship.Implements(
            typeof(HashMap<,>),
            typeof(StatefulDataStructure),
            "DSAExperimentation/DataStructures/Associative/HashMap.cs"),
        Relationship.Implements(
            typeof(DynamicArray<>),
            typeof(SuffixExtremumGreedy),
            "DSAExperimentation/DataStructures/Sequences/Arrays/DynamicArray.cs"),
        Relationship.Implements(
            typeof(AllRootToLeafPaths),
            typeof(TreePathTraversal),
            "DSAExperimentation/Algorithms/Graphs/Dags/Trees/Paths/AllRootToLeafPaths.cs"),
        Relationship.Implements(
            typeof(DynamicArray<>),
            typeof(TwoLargestBoundGain),
            "DSAExperimentation/DataStructures/Sequences/Arrays/DynamicArray.cs"),
    ];
}
