using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Experiments.Families.GameSearch;

namespace DSAExperimentation.Tests.Domain.Games.PositionalGames;

// The bitboard game's configurations, each running BitboardGameContractTests (program S), generated from
// BitboardGameContractsConfigurations (phase 5), one per configuration declared Verified.
[LawConfigurations(typeof(BitboardGameContractsConfigurations))]
public static partial class BitboardGameContracts;
