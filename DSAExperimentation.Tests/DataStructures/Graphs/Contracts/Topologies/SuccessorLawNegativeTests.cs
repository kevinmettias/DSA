using DSAExperimentation.DataStructures.Graphs.Contracts.Ordering;
using DSAExperimentation.DataStructures.Graphs.Contracts.Topologies;
using DSAExperimentation.Tests.DataStructures.Graphs.Fixtures;

namespace DSAExperimentation.Tests.DataStructures.Graphs.Contracts.Topologies;

// The suites' own proof: each law is handed a graph that breaks it, and must report the defect.
// Without these a suite could pass because it checks nothing.
public sealed partial class SuccessorLawNegativeTests
{
    [Fact]
    public void DagLaw_TwoNodeCycle_ReportsTheCycle() => Assert.NotEmpty(CycleViolations());

    [Fact]
    public void TreeLaw_SharedDescendant_ReportsTheSharing() =>
        Assert.NotEmpty(SuccessorLaws.TreeViolations<
            TestNode, StaticDagSuccessors<TestTopology, TestNode, ListChildren<TestNode>>, ListChildren<TestNode>>(
            default, [TestGraphs.Diamond()]));

    private static IReadOnlyList<string> CycleViolations()
    {
        var a = new TestNode("A");
        var b = new TestNode("B");
        a.Children.Add(b);
        b.Children.Add(a);

        return SuccessorLaws.DagViolations<
            TestNode, StaticDagSuccessors<TestTopology, TestNode, ListChildren<TestNode>>, ListChildren<TestNode>>(
            default, [a]);
    }
}
