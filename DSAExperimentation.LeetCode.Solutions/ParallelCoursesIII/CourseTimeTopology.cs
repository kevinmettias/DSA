using DSAExperimentation.DataStructures.Graphs.Contracts.Ordering;
using DSAExperimentation.DataStructures.Graphs.Contracts.Topologies;

namespace DSAExperimentation.LeetCode.Solutions.ParallelCoursesIII;

internal readonly struct CourseTimeTopology : IGraphTopology<CourseTimeNode, ListChildren<CourseTimeNode>>
{
    public static ListChildren<CourseTimeNode> GetChildren(CourseTimeNode node) => new(node.Successors);
}
