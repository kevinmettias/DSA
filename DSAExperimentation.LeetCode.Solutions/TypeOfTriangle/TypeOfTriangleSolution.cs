using DSAExperimentation.Domain.Mathematics.Geometry;
using DSAExperimentation.Algorithms.Sequences.Sorting;

namespace DSAExperimentation.LeetCode.Solutions.TypeOfTriangle;

// LeetCode 3024. Type of Triangle: classify the triangle three side lengths form -
// "none" if they can't form one at all, else "equilateral"/"isosceles"/"scalene".
//
// Both strategies check the same two facts - the triangle inequality, and how many
// of the three sides coincide - and differ only in whether the sides are compared
// pairwise as given, or sorted first so the inequality collapses to a single
// comparison against the largest side.
//
// The triangle inequality is the flat plane's (Domain/Mathematics/Geometry): the sorted arm
// asks EuclideanPolygons of its largest side. The pairwise baseline keeps its three
// inequalities, which compile tighter than finding the largest side to ask, and its tests hold
// them to EuclideanPolygons (ARCHITECTURE §17.5). The four answer strings are LeetCode's.
[LeetCodeQuestion("type-of-triangle", LeetCodeAnswerOrder.AsWritten)]
internal static class TypeOfTriangleSolution
{
    private const string None = "none";
    private const string Equilateral = "equilateral";
    private const string Isosceles = "isosceles";
    private const string Scalene = "scalene";

    // Checks the triangle inequality across all three pairs directly, and counts
    // coincidences the same way - no sorting, so nothing else in this repo is
    // composed here at all. The arm the sorting-based strategy below is measured
    // against.
    public static string ClassifyByDirectComparison(int[] sides)
    {
        var (first, second, third) = (sides[0], sides[1], sides[2]);

        if (IsTriangleInequalityViolated(first, second, third))
        {
            return None;
        }

        if (first == second && second == third)
        {
            return Equilateral;
        }

        return HasTwoEqualSides(first, second, third) ? Isosceles : Scalene;
    }

    // Any one of the three triangle inequalities failing leaves no triangle at all.
    private static bool IsTriangleInequalityViolated(int firstSide, int secondSide, int thirdSide)
        => firstSide + secondSide <= thirdSide
            || firstSide + thirdSide <= secondSide
            || secondSide + thirdSide <= firstSide;

    // Two of the three sides coincide, which is all "isosceles" needs once
    // "equilateral" has been ruled out.
    private static bool HasTwoEqualSides(int firstSide, int secondSide, int thirdSide)
        => firstSide == secondSide || secondSide == thirdSide || firstSide == thirdSide;

    // This repo's own MergeSort, run over a copy so the caller's array is never
    // mutated: once sorted ascending, the triangle inequality is a single
    // comparison of the two smaller sides against the largest, and coincidence
    // checks only ever need to look at adjacent pairs.
    public static string ClassifyByMergeSort(int[] sides)
    {
        var sorted = new[] { sides[0], sides[1], sides[2] };
        MergeSort.Sort(sorted);

        var (smallest, middle, largest) = (sorted[0], sorted[1], sorted[2]);

        if (!EuclideanPolygons.CanClose(largest, smallest + middle))
        {
            return None;
        }

        if (smallest == largest)
        {
            return Equilateral;
        }

        return smallest == middle || middle == largest ? Isosceles : Scalene;
    }
}
