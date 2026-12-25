using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Experiments.Families.Folding;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Folding.Maintenance;

// Every way of keeping the results of a fold, each running MaintainedFoldContractTests, generated from
// FoldMaintenanceConfigurations, one per configuration declared Verified.
[LawConfigurations(typeof(FoldMaintenanceConfigurations))]
public static partial class MaintainedFoldContracts;
