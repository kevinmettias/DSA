using DSAExperimentation.Tests.DataStructures.Graphs.Fixtures;
using DSAExperimentation.Algorithms.Graphs.Reducing;

namespace DSAExperimentation.Tests.Algorithms.Graphs.Reducing.Fixtures;

// Records each Enter as the node's name and is done once three names are in. FirstThreeNamesReduceAlgebra
// without the Exit, for an order that raises Enter alone.
internal readonly struct FirstThreeEnteredReduceAlgebra : IReduceAlgebra<TestNode, string>
{
    private const int NamesWanted = 3;

    public static string Seed => "";

    public static bool StopsEarly => true;

    public static string Enter(string state, TestNode node, int depth) => $"{state}{node.Name}";

    public static bool IsDone(string state) => state.Length >= NamesWanted;
}
