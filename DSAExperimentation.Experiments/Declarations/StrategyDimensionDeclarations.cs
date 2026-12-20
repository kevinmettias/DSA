using DSAExperimentation.Experiments.Families.Folding;
using DSAExperimentation.Experiments.Families.Trees;

namespace DSAExperimentation.Experiments.Declarations;

// The strategy-dimension declarations (ARCHITECTURE 21.10): implementation templates and the
// realizations their configurations select. The model starts with the two families whose derivation
// paths and template rung differences the external review named; more families extend it without
// changing the declaration attributes. Findings holds the structural checks the declaration tests run.
/// <summary>The declared implementation templates and configuration dimension selections.</summary>
public static class StrategyDimensionDeclarations
{
    /// <summary>Gets every declared implementation template.</summary>
    public static IReadOnlyList<ImplementationTemplate> Templates { get; } =
    [
        // Right-to-left binary tree construction family.
        Template(
            typeof(RightToLeftBinaryTreeConstructionConfigurations),
            "RightToLeftBinaryTree",
            Rung.FullySpecialized,
            "Encodes the tree guarantee, two child slots, right-to-left child order and dedicated storage directly.",
            Bound(StrategyDimension.Identity, "dense integer vertex indices", "dense integer indices"),
            Bound(StrategyDimension.Topology, "the constructor validates slots, unique parent, one root and reachability", "tree"),
            Eliminated(StrategyDimension.Arity, "two child slots are fixed in the left and right arrays; no arity witness remains"),
            Eliminated(StrategyDimension.ChildOrder, "right-to-left order is encoded in the fixed slot layout"),
            Eliminated(StrategyDimension.Storage, "two arrays are owned directly; no storage abstraction remains"),
            NotApplicable(StrategyDimension.Balance, "the tree is given and construction never rebalances it"),
            Bound(StrategyDimension.Access, "vertices are dense indices; the constructor finds the root", "root and child slot arrays"),
            NotApplicable(StrategyDimension.Algebra, "construction builds a representation and combines no elements"),
            NotApplicable(StrategyDimension.Workspace, "the only storage is the copied tree arrays"),
            Bound(StrategyDimension.Execution, "construction copies and validates the arrays once", "direct array copy")),
        Template(
            typeof(RightToLeftBinaryTreeConstructionConfigurations),
            "BoundedTree",
            Rung.PartiallyBound,
            "Fixes tree topology and a flattened positions array; arity and child order remain type parameters.",
            Bound(StrategyDimension.Identity, "vertices are dense positions in the flattened array", "dense integer indices"),
            Bound(StrategyDimension.Topology, "the bounded tree checks the tree shape over its positions", "tree"),
            Open(StrategyDimension.Arity, "the degree is an IArity type argument", "two", "d-ary"),
            Open(StrategyDimension.ChildOrder, "the child order is a type argument", "left-before-right", "right-before-left"),
            Bound(StrategyDimension.Storage, "children live in one array indexed by vertex times degree", "flattened positions array"),
            NotApplicable(StrategyDimension.Balance, "the tree is given and construction never rebalances it"),
            Bound(StrategyDimension.Access, "a child is read by its position slot", "position slots"),
            NotApplicable(StrategyDimension.Algebra, "construction builds a representation and combines no elements"),
            NotApplicable(StrategyDimension.Workspace, "the positions array is the representation itself"),
            Bound(StrategyDimension.Execution, "construction copies and checks the positions array once", "array copy and validation")),
        Template(
            typeof(RightToLeftBinaryTreeConstructionConfigurations),
            "PositionalDag",
            Rung.Closed,
            "Compresses edges into runs and proves acyclicity with the library's topological sort.",
            Bound(StrategyDimension.Identity, "vertices are dense integer indices", "dense integer indices"),
            Bound(StrategyDimension.Topology, "positional DAG construction proves acyclicity", "acyclic"),
            Open(StrategyDimension.Arity, "the consumer fixes the slot count", "two", "d-ary"),
            Open(StrategyDimension.ChildOrder, "the consumer fixes the child order", "left-before-right", "right-before-left"),
            Bound(StrategyDimension.Storage, "edges are stored as compressed flat runs", "compressed flat edge arrays"),
            NotApplicable(StrategyDimension.Balance, "a DAG is given and construction never rebalances it"),
            Bound(StrategyDimension.Access, "successors are read in position order", "position-ordered successors"),
            NotApplicable(StrategyDimension.Algebra, "construction builds a representation and combines no elements"),
            Bound(StrategyDimension.Workspace, "the compressed edge runs are the representation", "compressed edge run arrays"),
            Bound(StrategyDimension.Execution, "construction sorts runs, checks acyclicity and wraps the DAG", "sort runs, topological check and wrappers")),
        Template(
            typeof(RightToLeftBinaryTreeConstructionConfigurations),
            "PositionalGraph",
            Rung.StaticallyComposed,
            "Stores the graph positionally; topology, arity and child order stay open while the representation is bound.",
            Open(StrategyDimension.Identity, "the graph indexes its vertices densely", "dense integer indices"),
            Open(StrategyDimension.Topology, "the consumer may rely on any graph shape it verifies", "general graph", "acyclic", "tree"),
            Open(StrategyDimension.Arity, "the consumer fixes the slot count", "two", "d-ary"),
            Open(StrategyDimension.ChildOrder, "the consumer fixes the child order", "left-before-right", "right-before-left"),
            Bound(StrategyDimension.Storage, "edges are stored positionally as flat arrays", "flat edge arrays"),
            NotApplicable(StrategyDimension.Balance, "a graph is given and construction never rebalances it"),
            Bound(StrategyDimension.Access, "successors are read in position order", "position-ordered successors"),
            NotApplicable(StrategyDimension.Algebra, "construction builds a representation and combines no elements"),
            Bound(StrategyDimension.Workspace, "the flat edge arrays are the representation", "flat edge arrays"),
            Bound(StrategyDimension.Execution, "construction sorts positional edges and runs the shape check", "positional edge sort and shape checks")),
        Template(
            typeof(RightToLeftBinaryTreeConstructionConfigurations),
            "BinaryTreeForm",
            Rung.Closed,
            "Validates the neutral binary-tree form once; a slot view encodes the two fixed slots.",
            Bound(StrategyDimension.Identity, "form nodes are dense integer indices", "dense integer node indices"),
            Bound(StrategyDimension.Topology, "the form validates slots, unique parent, root and reachability once", "tree"),
            Bound(StrategyDimension.Arity, "every node owns exactly two slots", "two fixed slots"),
            Open(StrategyDimension.ChildOrder, "the caller reads the two slots in its chosen order", "left-before-right", "right-before-left"),
            Open(StrategyDimension.Storage, "the slot view reads either the form arrays or linked nodes", "form arrays", "linked nodes"),
            NotApplicable(StrategyDimension.Balance, "the tree is given and construction never rebalances it"),
            Bound(StrategyDimension.Access, "a child is read through its left or right slot", "two slots per node"),
            NotApplicable(StrategyDimension.Algebra, "construction builds a representation and combines no elements"),
            Bound(StrategyDimension.Workspace, "the validated form arrays are the workspace", "form arrays"),
            Bound(StrategyDimension.Execution, "validation runs once, then a slot read reaches the root", "validate once then slot read")),

        // Binary-tree fold-form family.
        Template(
            typeof(BinaryTreeFoldFormConfigurations),
            "HandWrittenRecursion",
            Rung.FullySpecialized,
            "Hand-written recursion over the node's own left and right fields.",
            Bound(StrategyDimension.Topology, "the recursion assumes a tree supplied by the caller", "tree"),
            Bound(StrategyDimension.Arity, "the node exposes left and right by name", "two named slots"),
            Bound(StrategyDimension.ChildOrder, "left is folded before right by the field names", "left then right"),
            Bound(StrategyDimension.Storage, "the tree is linked BinaryTreeNode instances", "linked nodes"),
            NotApplicable(StrategyDimension.Balance, "the fold never restructures the given tree"),
            NotApplicable(StrategyDimension.Identity, "the node reference is the identity; no identity strategy varies"),
            Bound(StrategyDimension.Access, "children are the node's Left and Right fields", "node fields"),
            Bound(StrategyDimension.Algebra, "the fold computes the height-and-size product", "height-and-size product"),
            Eliminated(StrategyDimension.Workspace, "no temporary result arrays: the call stack holds recursive results"),
            Bound(StrategyDimension.Execution, "the recursion is written by hand", "hand-written recursion")),
        Template(
            typeof(BinaryTreeFoldFormConfigurations),
            "MaterializedProjections",
            Rung.Closed,
            "TreeMetrics' general fold materializes child results into arrays at every node.",
            Bound(StrategyDimension.Topology, "the fold assumes a tree supplied by the caller", "tree"),
            Open(StrategyDimension.Arity, "the children view accepts a node's slots", "two slots", "n-ary children"),
            Open(StrategyDimension.ChildOrder, "the source order reaches the fold", "left then right", "right then left"),
            Bound(StrategyDimension.Storage, "the tree is linked BinaryTreeNode instances", "linked nodes"),
            NotApplicable(StrategyDimension.Balance, "the fold never restructures the given tree"),
            NotApplicable(StrategyDimension.Identity, "the node reference is the identity; no identity strategy varies"),
            Bound(StrategyDimension.Access, "children arrive through a children view", "children view"),
            Bound(StrategyDimension.Algebra, "the fold computes the height-and-size product", "height-and-size product"),
            Bound(StrategyDimension.Workspace, "each node materializes child result pairs into arrays", "two arrays per node"),
            Bound(StrategyDimension.Execution, "the general engine materializes projections", "materialized projections")),
        Template(
            typeof(BinaryTreeFoldFormConfigurations),
            "ProjectedChildViews",
            Rung.Closed,
            "The general fold reads projected child views in place rather than copying them.",
            Bound(StrategyDimension.Topology, "the fold assumes a tree supplied by the caller", "tree"),
            Open(StrategyDimension.Arity, "the children view accepts a node's slots", "two slots", "n-ary children"),
            Open(StrategyDimension.ChildOrder, "the source order reaches the fold", "left then right", "right then left"),
            Bound(StrategyDimension.Storage, "the tree is linked BinaryTreeNode instances", "linked nodes"),
            NotApplicable(StrategyDimension.Balance, "the fold never restructures the given tree"),
            NotApplicable(StrategyDimension.Identity, "the node reference is the identity; no identity strategy varies"),
            Bound(StrategyDimension.Access, "each component reads its half of the child pairs in place", "projected child views"),
            Bound(StrategyDimension.Algebra, "the fold computes the height-and-size product", "height-and-size product"),
            Bound(StrategyDimension.Workspace, "views over the children's result pairs, no copy per node", "views over children"),
            Bound(StrategyDimension.Execution, "the general engine reads projected views", "projected child views")),
        Template(
            typeof(BinaryTreeFoldFormConfigurations),
            "IncrementalCombination",
            Rung.Closed,
            "The general fold accumulates each child result one at a time.",
            Bound(StrategyDimension.Topology, "the fold assumes a tree supplied by the caller", "tree"),
            Open(StrategyDimension.Arity, "the children view accepts a node's slots", "two slots", "n-ary children"),
            Open(StrategyDimension.ChildOrder, "the source order reaches the fold", "left then right", "right then left"),
            Bound(StrategyDimension.Storage, "the tree is linked BinaryTreeNode instances", "linked nodes"),
            NotApplicable(StrategyDimension.Balance, "the fold never restructures the given tree"),
            NotApplicable(StrategyDimension.Identity, "the node reference is the identity; no identity strategy varies"),
            Bound(StrategyDimension.Access, "children are added one at a time into an accumulator", "incremental child accumulation"),
            Bound(StrategyDimension.Algebra, "the fold computes the height-and-size product", "height-and-size product"),
            Eliminated(StrategyDimension.Workspace, "no per-node child arrays: the accumulator holds the running result"),
            Bound(StrategyDimension.Execution, "the general engine combines incrementally", "incremental combination")),
        Template(
            typeof(BinaryTreeFoldFormConfigurations),
            "BinarySlotFold",
            Rung.PartiallySpecialized,
            "Binds arity to two named slots and eliminates the children view and span algebra; representation and algebra stay open.",
            Bound(StrategyDimension.Topology, "the fold assumes a tree supplied by the caller", "tree"),
            Bound(StrategyDimension.Arity, "two slots are named left and right by IBinaryChildSlots", "two named slots"),
            Bound(StrategyDimension.ChildOrder, "left and right results are combined by name", "left then right"),
            Open(StrategyDimension.Storage, "the slots source reaches linked nodes or value vertices", "linked nodes", "value vertices"),
            NotApplicable(StrategyDimension.Balance, "the fold never restructures the given tree"),
            Open(StrategyDimension.Identity, "the slots source supplies the vertex identity", "node references", "value vertices"),
            Eliminated(StrategyDimension.Access, "the children view is gone: left and right results are named directly"),
            Open(StrategyDimension.Algebra, "any IBinarySlotFoldAlgebra combines the two child results", "height-and-size product", "any binary slot algebra"),
            Eliminated(StrategyDimension.Workspace, "no children view, span or result stack is allocated"),
            Bound(StrategyDimension.Execution, "recursion combines each node's two slot results directly", "recursive slot fold")),
        Template(
            typeof(BinaryTreeFoldFormConfigurations),
            "HandFusedProduct",
            Rung.Closed,
            "A hand-fused recursion computes the height-and-size product without generic algebra machinery.",
            Bound(StrategyDimension.Topology, "the recursion assumes a tree supplied by the caller", "tree"),
            Bound(StrategyDimension.Arity, "the node exposes left and right by name", "two named slots"),
            Bound(StrategyDimension.ChildOrder, "left is folded before right by the field names", "left then right"),
            Bound(StrategyDimension.Storage, "the tree is linked BinaryTreeNode instances", "linked nodes"),
            NotApplicable(StrategyDimension.Balance, "the fold never restructures the given tree"),
            NotApplicable(StrategyDimension.Identity, "the node reference is the identity; no identity strategy varies"),
            Bound(StrategyDimension.Access, "children are the node's Left and Right fields", "node fields"),
            Bound(StrategyDimension.Algebra, "the height-and-size product is hand-fused", "hand-fused height-and-size"),
            Eliminated(StrategyDimension.Workspace, "no temporary result arrays or child views are allocated"),
            Bound(StrategyDimension.Execution, "the recursion is hand-fused for the product", "hand-fused recursion")),
    ];

    /// <summary>Gets every declared configuration's template and selected realizations.</summary>
    public static IReadOnlyList<ConfigurationDimensions> Configurations { get; } =
    [
        // Right-to-left binary tree construction family.
        Configure(
            typeof(RightToLeftBinaryTreeConstructionConfigurations), "Dedicated", "RightToLeftBinaryTree",
            Select(StrategyDimension.Identity, "dense integer indices"),
            Select(StrategyDimension.Topology, "tree"),
            Select(StrategyDimension.Access, "root and child slot arrays"),
            Select(StrategyDimension.Execution, "direct array copy")),
        Configure(
            typeof(RightToLeftBinaryTreeConstructionConfigurations), "BoundedTree", "BoundedTree",
            Select(StrategyDimension.Identity, "dense integer indices"),
            Select(StrategyDimension.Topology, "tree"),
            Select(StrategyDimension.Arity, "two"),
            Select(StrategyDimension.ChildOrder, "left-before-right"),
            Select(StrategyDimension.Storage, "flattened positions array"),
            Select(StrategyDimension.Access, "position slots"),
            Select(StrategyDimension.Execution, "array copy and validation")),
        Configure(
            typeof(RightToLeftBinaryTreeConstructionConfigurations), "PositionalDagConfigured", "PositionalDag",
            Select(StrategyDimension.Identity, "dense integer indices"),
            Select(StrategyDimension.Topology, "acyclic"),
            Select(StrategyDimension.Arity, "two"),
            Select(StrategyDimension.ChildOrder, "right-before-left"),
            Select(StrategyDimension.Storage, "compressed flat edge arrays"),
            Select(StrategyDimension.Access, "position-ordered successors"),
            Select(StrategyDimension.Workspace, "compressed edge run arrays"),
            Select(StrategyDimension.Execution, "sort runs, topological check and wrappers")),
        Configure(
            typeof(RightToLeftBinaryTreeConstructionConfigurations), "PositionalGraphConfigured", "PositionalGraph",
            Select(StrategyDimension.Identity, "dense integer indices"),
            Select(StrategyDimension.Topology, "general graph"),
            Select(StrategyDimension.Arity, "two"),
            Select(StrategyDimension.ChildOrder, "right-before-left"),
            Select(StrategyDimension.Storage, "flat edge arrays"),
            Select(StrategyDimension.Access, "position-ordered successors"),
            Select(StrategyDimension.Workspace, "flat edge arrays"),
            Select(StrategyDimension.Execution, "positional edge sort and shape checks")),
        Configure(
            typeof(RightToLeftBinaryTreeConstructionConfigurations), "SlotTreeOverForm", "BinaryTreeForm",
            Select(StrategyDimension.Identity, "dense integer node indices"),
            Select(StrategyDimension.Topology, "tree"),
            Select(StrategyDimension.Arity, "two fixed slots"),
            Select(StrategyDimension.ChildOrder, "left-before-right"),
            Select(StrategyDimension.Storage, "form arrays"),
            Select(StrategyDimension.Access, "two slots per node"),
            Select(StrategyDimension.Workspace, "form arrays"),
            Select(StrategyDimension.Execution, "validate once then slot read")),
        Configure(
            typeof(RightToLeftBinaryTreeConstructionConfigurations), "SlotTreeOverLinkedNodes", "BinaryTreeForm",
            Select(StrategyDimension.Identity, "dense integer node indices"),
            Select(StrategyDimension.Topology, "tree"),
            Select(StrategyDimension.Arity, "two fixed slots"),
            Select(StrategyDimension.ChildOrder, "left-before-right"),
            Select(StrategyDimension.Storage, "linked nodes"),
            Select(StrategyDimension.Access, "two slots per node"),
            Select(StrategyDimension.Workspace, "form arrays"),
            Select(StrategyDimension.Execution, "validate once then slot read")),

        // Binary-tree fold-form family.
        Configure(
            typeof(BinaryTreeFoldFormConfigurations), "HandWrittenRecursion", "HandWrittenRecursion",
            Select(StrategyDimension.Topology, "tree"),
            Select(StrategyDimension.Arity, "two named slots"),
            Select(StrategyDimension.ChildOrder, "left then right"),
            Select(StrategyDimension.Storage, "linked nodes"),
            Select(StrategyDimension.Access, "node fields"),
            Select(StrategyDimension.Algebra, "height-and-size product"),
            Select(StrategyDimension.Execution, "hand-written recursion")),
        Configure(
            typeof(BinaryTreeFoldFormConfigurations), "MaterializedProjections", "MaterializedProjections",
            Select(StrategyDimension.Topology, "tree"),
            Select(StrategyDimension.Arity, "two slots"),
            Select(StrategyDimension.ChildOrder, "left then right"),
            Select(StrategyDimension.Storage, "linked nodes"),
            Select(StrategyDimension.Access, "children view"),
            Select(StrategyDimension.Algebra, "height-and-size product"),
            Select(StrategyDimension.Workspace, "two arrays per node"),
            Select(StrategyDimension.Execution, "materialized projections")),
        Configure(
            typeof(BinaryTreeFoldFormConfigurations), "ProjectedChildViews", "ProjectedChildViews",
            Select(StrategyDimension.Topology, "tree"),
            Select(StrategyDimension.Arity, "two slots"),
            Select(StrategyDimension.ChildOrder, "left then right"),
            Select(StrategyDimension.Storage, "linked nodes"),
            Select(StrategyDimension.Access, "projected child views"),
            Select(StrategyDimension.Algebra, "height-and-size product"),
            Select(StrategyDimension.Workspace, "views over children"),
            Select(StrategyDimension.Execution, "projected child views")),
        Configure(
            typeof(BinaryTreeFoldFormConfigurations), "IncrementalCombination", "IncrementalCombination",
            Select(StrategyDimension.Topology, "tree"),
            Select(StrategyDimension.Arity, "two slots"),
            Select(StrategyDimension.ChildOrder, "left then right"),
            Select(StrategyDimension.Storage, "linked nodes"),
            Select(StrategyDimension.Access, "incremental child accumulation"),
            Select(StrategyDimension.Algebra, "height-and-size product"),
            Select(StrategyDimension.Execution, "incremental combination")),
        Configure(
            typeof(BinaryTreeFoldFormConfigurations), "BinaryFoldOverSlots", "BinarySlotFold",
            Select(StrategyDimension.Topology, "tree"),
            Select(StrategyDimension.Arity, "two named slots"),
            Select(StrategyDimension.ChildOrder, "left then right"),
            Select(StrategyDimension.Storage, "linked nodes"),
            Select(StrategyDimension.Identity, "node references"),
            Select(StrategyDimension.Algebra, "height-and-size product"),
            Select(StrategyDimension.Execution, "recursive slot fold")),
        Configure(
            typeof(BinaryTreeFoldFormConfigurations), "HandFusedProduct", "HandFusedProduct",
            Select(StrategyDimension.Topology, "tree"),
            Select(StrategyDimension.Arity, "two named slots"),
            Select(StrategyDimension.ChildOrder, "left then right"),
            Select(StrategyDimension.Storage, "linked nodes"),
            Select(StrategyDimension.Access, "node fields"),
            Select(StrategyDimension.Algebra, "hand-fused height-and-size"),
            Select(StrategyDimension.Execution, "hand-fused recursion")),
    ];

    /// <summary>Gets the templates declared for a family declaration class.</summary>
    /// <param name="family">The family declaration class.</param>
    /// <returns>The family's templates, in declaration order.</returns>
    public static IReadOnlyList<ImplementationTemplate> TemplatesOf(Type family) =>
        [.. Templates.Where(template => template.Family == family)];

    /// <summary>Gets the dimension selections of one configuration, or null when the family is not modeled yet.</summary>
    /// <param name="family">The family declaration class.</param>
    /// <param name="configuration">The configuration's name.</param>
    /// <returns>The configuration's template and selections, or null.</returns>
    public static ConfigurationDimensions? ConfigurationOf(Type family, string configuration) =>
        Configurations.FirstOrDefault(entry => entry.Family == family && entry.Configuration == configuration);

    /// <summary>Checks the model against the declared families and configurations.</summary>
    /// <param name="families">Every declared family.</param>
    /// <returns>One finding for each structural defect; empty when the model is consistent.</returns>
    public static IReadOnlyList<string> Findings(IReadOnlyList<DeclaredFamily> families)
    {
        var findings = new List<string>();
        var familyByType = families.ToDictionary(family => family.Declaration);
        var configurationNames = families.ToDictionary(family => family.Declaration, family => family.Configurations.Select(configuration => configuration.Name).ToHashSet(StringComparer.Ordinal));

        foreach (var group in Templates.GroupBy(template => template.Family))
        {
            if (!familyByType.ContainsKey(group.Key))
            {
                findings.Add($"template family {group.Key.Name} is not declared");
                continue;
            }

            foreach (var duplicate in group.GroupBy(template => template.Name, StringComparer.Ordinal).Where(names => names.Count() > 1))
            {
                findings.Add($"{group.Key.Name} declares template {duplicate.Key} more than once");
            }

            foreach (var template in group)
            {
                CheckTemplate(template, findings);
            }

            var modeled = Configurations.Where(entry => entry.Family == group.Key).Select(entry => entry.Configuration).ToHashSet(StringComparer.Ordinal);
            foreach (var missing in configurationNames[group.Key].Where(name => !modeled.Contains(name)).Order(StringComparer.Ordinal))
            {
                findings.Add($"{group.Key.Name} models templates but its configuration {missing} has no dimension declaration");
            }
        }

        CheckConfigurations(familyByType, configurationNames, findings);
        return findings;
    }

    private static void CheckTemplate(ImplementationTemplate template, List<string> findings)
    {
        if (string.IsNullOrWhiteSpace(template.Machinery))
        {
            findings.Add($"{template.Family.Name}.{template.Name} states no machinery");
        }

        foreach (var duplicate in template.Dimensions.GroupBy(dimension => dimension.Dimension).Where(group => group.Count() > 1))
        {
            findings.Add($"{template.Family.Name}.{template.Name} declares dimension {duplicate.Key} more than once");
        }

        foreach (var dimension in template.Dimensions)
        {
            if (string.IsNullOrWhiteSpace(dimension.Compatibility))
            {
                findings.Add($"{template.Family.Name}.{template.Name} dimension {dimension.Dimension} has no compatibility statement");
            }

            if (dimension.State is ImplementationDimensionState.Open or ImplementationDimensionState.Bound)
            {
                if (dimension.ValidRealizations.Count == 0)
                {
                    findings.Add($"{template.Family.Name}.{template.Name} dimension {dimension.Dimension} is {dimension.State} with no valid realization");
                }

                if (dimension.ValidRealizations.Distinct(StringComparer.Ordinal).Count() != dimension.ValidRealizations.Count)
                {
                    findings.Add($"{template.Family.Name}.{template.Name} dimension {dimension.Dimension} repeats a valid realization");
                }
            }
            else if (dimension.ValidRealizations.Count != 0)
            {
                findings.Add($"{template.Family.Name}.{template.Name} dimension {dimension.Dimension} is {dimension.State} but lists valid realizations");
            }
        }
    }

    private static void CheckConfigurations(
        IReadOnlyDictionary<Type, DeclaredFamily> families,
        IReadOnlyDictionary<Type, HashSet<string>> configurationNames,
        List<string> findings)
    {
        foreach (var entry in Configurations)
        {
            if (!families.ContainsKey(entry.Family))
            {
                findings.Add($"configuration {entry.Family.Name}.{entry.Configuration} names an undeclared family");
                continue;
            }

            if (!configurationNames[entry.Family].Contains(entry.Configuration))
            {
                findings.Add($"{entry.Family.Name}.{entry.Configuration} is not a declared configuration");
            }

            var template = Templates.FirstOrDefault(candidate => candidate.Family == entry.Family && candidate.Name == entry.Template);
            if (template is null)
            {
                findings.Add($"{entry.Family.Name}.{entry.Configuration} names template {entry.Template}, which the family does not declare");
                continue;
            }

            var applicable = template.Dimensions
                .Where(dimension => dimension.State is ImplementationDimensionState.Open or ImplementationDimensionState.Bound)
                .ToDictionary(dimension => dimension.Dimension);

            foreach (var duplicate in entry.Selections.GroupBy(selection => selection.Dimension).Where(group => group.Count() > 1))
            {
                findings.Add($"{entry.Family.Name}.{entry.Configuration} selects dimension {duplicate.Key} more than once");
            }

            foreach (var selection in entry.Selections)
            {
                if (!applicable.TryGetValue(selection.Dimension, out var dimension))
                {
                    findings.Add($"{entry.Family.Name}.{entry.Configuration} selects {selection.Dimension}, which template {template.Name} does not make applicable");

                    continue;
                }

                if (!dimension.ValidRealizations.Contains(selection.Realization, StringComparer.Ordinal))
                {
                    findings.Add($"{entry.Family.Name}.{entry.Configuration} selects {selection.Realization} for {selection.Dimension}, not one of template {template.Name}'s valid realizations");
                }
            }

            foreach (var missing in applicable.Keys.Where(dimension => entry.Selections.All(selection => selection.Dimension != dimension)))
            {
                findings.Add($"{entry.Family.Name}.{entry.Configuration} does not select a realization for {missing}");
            }
        }
    }

    private static ImplementationTemplate Template(
        Type family,
        string name,
        Rung rung,
        string machinery,
        params ImplementationDimension[] dimensions) =>
        new(family, name, rung, machinery, dimensions);

    private static ConfigurationDimensions Configure(
        Type family,
        string configuration,
        string template,
        params DimensionRealization[] selections) =>
        new(family, configuration, template, selections);

    private static DimensionRealization Select(StrategyDimension dimension, string realization) =>
        new(dimension, realization);

    private static ImplementationDimension Open(StrategyDimension dimension, string compatibility, params string[] validRealizations) =>
        new(dimension, ImplementationDimensionState.Open, validRealizations, compatibility);

    private static ImplementationDimension Bound(StrategyDimension dimension, string compatibility, params string[] validRealizations) =>
        new(dimension, ImplementationDimensionState.Bound, validRealizations, compatibility);

    private static ImplementationDimension Eliminated(StrategyDimension dimension, string compatibility) =>
        new(dimension, ImplementationDimensionState.Eliminated, [], compatibility);

    private static ImplementationDimension NotApplicable(StrategyDimension dimension, string compatibility) =>
        new(dimension, ImplementationDimensionState.NotApplicable, [], compatibility);
}
