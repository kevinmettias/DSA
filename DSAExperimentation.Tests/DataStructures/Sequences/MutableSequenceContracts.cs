using DSAExperimentation.DataStructures.Sequences;
using DSAExperimentation.DataStructures.Sequences.Arrays;

namespace DSAExperimentation.Tests.DataStructures.Sequences;

// The mutable random-access sequence's configurations, each running MutableSequenceContractTests (program S): the
// array, the dynamic array, the BCL list and the segments.
public static partial class MutableSequenceContracts
{
    /// <summary>The array.</summary>
    public sealed class OverArray : MutableSequenceContractTests<ArrayIndexedSequence<int>>
    {
        protected override ArrayIndexedSequence<int> Create(int[] values) => new([.. values]);
    }

    /// <summary>The dynamic array.</summary>
    public sealed class OverDynamicArray : MutableSequenceContractTests<DynamicArrayIndexedSequence<int>>
    {
        protected override DynamicArrayIndexedSequence<int> Create(int[] values)
        {
            var array = new DynamicArray<int>();

            foreach (var value in values)
            {
                array.Add(value);
            }

            return new(array);
        }
    }

    /// <summary>The BCL list.</summary>
    public sealed class OverList : MutableSequenceContractTests<ListIndexedSequence<int>>
    {
        protected override ListIndexedSequence<int> Create(int[] values) => new([.. values]);
    }

    /// <summary>The segments.</summary>
    public sealed class Segmented : MutableSequenceContractTests<SegmentedIndexedSequence<int>>
    {
        protected override SegmentedIndexedSequence<int> Create(int[] values) => new(values);
    }
}
