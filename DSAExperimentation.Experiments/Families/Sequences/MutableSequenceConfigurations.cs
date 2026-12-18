using DSAExperimentation.DataStructures.Sequences;
using DSAExperimentation.DataStructures.Sequences.Arrays;
using DSAExperimentation.Experiments.Declarations;

namespace DSAExperimentation.Experiments.Families.Sequences;

// The mutable random-access sequences (program S; phase 5): the array, the dynamic array, the BCL list and the
// segments, each running MutableSequenceContractTests. No benchmark yields one arm per configuration, so this family
// declares its law configurations only.
/// <summary>The mutable sequence family's configurations.</summary>
[Family(typeof(IMutableRandomAccessSequence<int>), LawSuite = "MutableSequenceContractTests")]
public static class MutableSequenceConfigurations
{
    /// <summary>The array.</summary>
    /// <param name="values">The values in order.</param>
    /// <returns>A sequence holding the values.</returns>
    [Configuration("OverArray", Rung.FullySpecialized, ConfigurationRole.Dedicated, ConfigurationStatus.Verified)]
    public static ArrayIndexedSequence<int> OverArray(int[] values) => new([.. values]);

    /// <summary>The dynamic array.</summary>
    /// <param name="values">The values in order.</param>
    /// <returns>A sequence holding the values.</returns>
    [Configuration("OverDynamicArray", Rung.FullySpecialized, ConfigurationRole.Dedicated, ConfigurationStatus.Verified)]
    public static DynamicArrayIndexedSequence<int> OverDynamicArray(int[] values)
    {
        var array = new DynamicArray<int>();

        foreach (var value in values)
        {
            array.Add(value);
        }

        return new(array);
    }

    /// <summary>The BCL list.</summary>
    /// <param name="values">The values in order.</param>
    /// <returns>A sequence holding the values.</returns>
    [Configuration("OverList", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Verified)]
    public static ListIndexedSequence<int> OverList(int[] values) => new([.. values]);

    /// <summary>The segments.</summary>
    /// <param name="values">The values in order.</param>
    /// <returns>A sequence holding the values.</returns>
    [Configuration("Segmented", Rung.ProblemMinimal, ConfigurationRole.ProblemMinimal, ConfigurationStatus.Verified)]
    public static SegmentedIndexedSequence<int> Segmented(int[] values) => new(values);
}
