using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Experiments.Families.Sequences;

namespace DSAExperimentation.Tests.DataStructures.Sequences.Cursors;

// The cursor sequence's configurations, each running CursorSequenceLawTests (program S): the two stacks, the indexed
// store and the gap buffer. They are generated from CursorSequenceConfigurations (phase 5), one per configuration
// declared Verified.
[LawConfigurations(typeof(CursorSequenceConfigurations))]
public static partial class CursorSequenceLaws;
