namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Ancestry;

// Every node's depth read off a pre-order tour (program S; shared by the lowest-common-ancestor arms that climb and
// by the readings that measure distance): a parent's position precedes its children's, so one pass in position order
// finds each parent's depth already set.
internal static class TourDepths
{
    public static int[] Of(PreOrderTour tour)
    {
        var depth = new int[tour.NodeCount];

        for (var position = 1; position < tour.NodeCount; position++)
        {
            var node = tour.NodeAt(position);
            depth[node] = depth[tour.ParentOf(node)] + 1;
        }

        return depth;
    }
}
