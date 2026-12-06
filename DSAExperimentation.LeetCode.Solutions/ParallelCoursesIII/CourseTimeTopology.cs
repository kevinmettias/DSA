using DSAExperimentation.DataStructures.Graphs;

namespace DSAExperimentation.LeetCode.Solutions.ParallelCoursesIII;

internal readonly struct CourseTimeTopology : IGraphTopology<CourseTimeNode, ListChildren<CourseTimeNode>>
{
    public static ListChildren<CourseTimeNode> GetChildren(CourseTimeNode node) => new(node.Successors);
}
