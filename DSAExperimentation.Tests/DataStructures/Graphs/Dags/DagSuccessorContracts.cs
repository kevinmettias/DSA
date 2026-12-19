using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Experiments.Families.Trees;

namespace DSAExperimentation.Tests.DataStructures.Graphs.Dags;

// The DAG-tier successor configurations, each running DagSuccessorsContractTests (program S), generated from
// DagSuccessorContractsConfigurations (phase 5), one per configuration declared Verified.
[LawConfigurations(typeof(DagSuccessorContractsConfigurations))]
public static partial class DagSuccessorContracts;
