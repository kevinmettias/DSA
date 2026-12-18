using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Experiments.Families.Sequences;

namespace DSAExperimentation.Tests.DataStructures.Sequences;

// The mutable random-access sequence's configurations, each running MutableSequenceContractTests (program S): the
// array, the dynamic array, the BCL list and the segments. They are generated from MutableSequenceConfigurations
// (phase 5), one per configuration declared Verified.
[LawConfigurations(typeof(MutableSequenceConfigurations))]
public static partial class MutableSequenceContracts;
