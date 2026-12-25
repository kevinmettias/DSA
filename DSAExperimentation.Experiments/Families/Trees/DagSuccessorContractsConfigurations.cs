using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Relations.Graphs;
using DSAExperimentation.Relations.Graphs.Acyclic;
using DSAExperimentation.Relations.Graphs.Acyclic.Editing;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary;
using DSAExperimentation.Relations.Graphs.Acyclic.Positional;
using DSAExperimentation.Relations.Graphs.Positional;

namespace DSAExperimentation.Experiments.Families.Trees;

// The DAG-tier successor configurations (program S; phase 5): the static DAG witness over a shared diamond, the
// positional DAG over the same diamond, the binary-tree form derived as a DAG, and an editable graph read from both
// ends. Each runs
// DagSuccessorsContractTests, whose hook type supplies the witness and its roots over a fixture.
/// <summary>The DAG successor contract family's configurations and their fixture hooks.</summary>
[Family(typeof(IDagSuccessors<,>), LawSuite = "DagSuccessorsContractTests")]
public static class DagSuccessorContractsConfigurations
{
    private const int Absent = BinaryTreeForm<int>.Absent;

    /// <summary>The hooks a DAG successor configuration gives the contract suite.</summary>
    /// <typeparam name="TSuccessors">The DAG witness type.</typeparam>
    /// <typeparam name="TVertex">The graph's vertex type.</typeparam>
    /// <typeparam name="TChildren">The vertex's children view type.</typeparam>
    public interface IDagSuccessorsHooks<TSuccessors, TVertex, TChildren>
        where TSuccessors : struct, IDagSuccessors<TVertex, TChildren>
        where TVertex : notnull
        where TChildren : struct, IChildren<TVertex>
    {
        /// <summary>Gets the successor witness over the fixture.</summary>
        static abstract TSuccessors Successors { get; }

        /// <summary>Gets the fixture's roots.</summary>
        static abstract IReadOnlyList<TVertex> Roots { get; }
    }

    /// <summary>The static DAG witness over a shared diamond.</summary>
    /// <returns>The witness.</returns>
    [Configuration("SharedDiamondDag", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Verified,
        LawSuiteArguments = new[] { typeof(RootedTreeNode), typeof(ListChildren<RootedTreeNode>), typeof(SharedDiamondDagHooks) })]
    public static StaticDagSuccessors<RootedTreeTopology, RootedTreeNode, ListChildren<RootedTreeNode>> SharedDiamondDag() => default;

    /// <summary>The positional DAG over a diamond.</summary>
    /// <returns>The witness.</returns>
    [Configuration("DiamondAsDag", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Verified,
        LawSuiteArguments = new[]
        {
            typeof(int),
            typeof(PositionalChildren),
            typeof(DiamondAsDagHooks),
        })]
    public static PositionalDagSuccessors<NaturalChildOrder<int, PositionalChildren>, PositionalChildren> DiamondAsDag() =>
        new(Diamond());

    /// <summary>The binary-tree form derived as a DAG.</summary>
    /// <returns>The witness.</returns>
    [Configuration("FormAsDag", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Verified,
        LawSuiteArguments = new[] { typeof(int), typeof(ChildSlotsChildren<int, BinaryTreeFormSlots<int>>), typeof(FormAsDagHooks) })]
    public static BinaryTreeFormDagSuccessors<int> FormAsDag() => new(SampleForm());

    /// <summary>An editable graph after two vertices have changed places.</summary>
    /// <returns>The witness.</returns>
    [Configuration("EditedDag", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Verified,
        LawSuiteArguments = new[] { typeof(int), typeof(ListChildren<int>), typeof(EditedDagHooks) })]
    public static DagRows EditedDag() => Exchanged().Rows;

    /// <summary>The same graph from each vertex to its parents.</summary>
    /// <returns>The witness.</returns>
    [Configuration("EditedDagTurnedRound", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Verified,
        LawSuiteArguments = new[] { typeof(int), typeof(ParentSlots), typeof(EditedDagTurnedRoundHooks) })]
    public static DagReaders EditedDagTurnedRound() => Exchanged().Readers;

    /// <summary>The shared diamond hooks.</summary>
    public readonly struct SharedDiamondDagHooks
        : IDagSuccessorsHooks<StaticDagSuccessors<RootedTreeTopology, RootedTreeNode, ListChildren<RootedTreeNode>>, RootedTreeNode, ListChildren<RootedTreeNode>>
    {
        private static readonly RootedTreeNode BuiltRoot = BuildRoot();

        /// <inheritdoc/>
        public static StaticDagSuccessors<RootedTreeTopology, RootedTreeNode, ListChildren<RootedTreeNode>> Successors => default;

        /// <inheritdoc/>
        public static IReadOnlyList<RootedTreeNode> Roots => [BuiltRoot];

        private static RootedTreeNode BuildRoot()
        {
            var root = new RootedTreeNode(0);
            var left = new RootedTreeNode(1);
            var right = new RootedTreeNode(2);
            var shared = new RootedTreeNode(3);
            root.Children.Add(left);
            root.Children.Add(right);
            left.Children.Add(shared);
            right.Children.Add(shared);

            return root;
        }
    }

    /// <summary>The edited graph's hooks.</summary>
    public readonly struct EditedDagHooks : IDagSuccessorsHooks<DagRows, int, ListChildren<int>>
    {
        /// <inheritdoc/>
        public static DagRows Successors => Exchanged().Rows;

        /// <inheritdoc/>
        public static IReadOnlyList<int> Roots => [0, 1, 2, 3];
    }

    /// <summary>The hooks of the edited graph turned round.</summary>
    public readonly struct EditedDagTurnedRoundHooks : IDagSuccessorsHooks<DagReaders, int, ParentSlots>
    {
        /// <inheritdoc/>
        public static DagReaders Successors => Exchanged().Readers;

        /// <inheritdoc/>
        public static IReadOnlyList<int> Roots => [0, 1, 2, 3];
    }

    /// <summary>The positional diamond hooks.</summary>
    public readonly struct DiamondAsDagHooks
        : IDagSuccessorsHooks<PositionalDagSuccessors<NaturalChildOrder<int, PositionalChildren>, PositionalChildren>, int, PositionalChildren>
    {
        private static readonly PositionalDag BuiltDiamond = Diamond();

        /// <inheritdoc/>
        public static PositionalDagSuccessors<NaturalChildOrder<int, PositionalChildren>, PositionalChildren> Successors =>
            new(BuiltDiamond);

        /// <inheritdoc/>
        public static IReadOnlyList<int> Roots => [0];
    }

    /// <summary>The form as DAG hooks.</summary>
    public readonly struct FormAsDagHooks
        : IDagSuccessorsHooks<BinaryTreeFormDagSuccessors<int>, int, ChildSlotsChildren<int, BinaryTreeFormSlots<int>>>
    {
        private static readonly BinaryTreeForm<int> Form = SampleForm();

        /// <inheritdoc/>
        public static BinaryTreeFormDagSuccessors<int> Successors => new(Form);

        /// <inheritdoc/>
        public static IReadOnlyList<int> Roots => [Form.Root];
    }

    private static PositionalDag Diamond() =>
        new(new PositionalGraph(4, [(0, 1, 0), (0, 2, 1), (1, 3, 0), (2, 3, 0)]));

    private static BinaryTreeForm<int> SampleForm() =>
        new(
            [1, 2, 3, 4, 5, 6],
            [1, 3, Absent, Absent, Absent, Absent],
            [2, 4, 5, Absent, Absent, Absent]);

    // A diamond whose top and one side have changed places.
    private static EditableDag Exchanged()
    {
        var graph = new EditableDag();
        var bottom = graph.AddVertex();
        var left = graph.AddVertex(bottom);
        var right = graph.AddVertex(bottom);
        var top = graph.AddVertex(left, right);
        graph.TryEdit(new(left, 0, 1, [top]), new(top, 0, 2, [right, bottom]));

        return graph;
    }
}
