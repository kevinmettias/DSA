using DSAExperimentation.Domain.Computing.Filesystem;
using DSAExperimentation.Domain.Computing.Paths;
using DSAExperimentation.Algorithms.Sequences.Sorting;

namespace DSAExperimentation.LeetCode.Solutions.RemoveSubFoldersFromTheFilesystem;

// LeetCode 1233. Remove Sub-Folders from the Filesystem: keep only the folders that
// are not contained in some other folder of the list. LeetCode accepts the answer in
// any order, which is what lets the two strategies below differ in the order they
// emit - the pairwise check keeps the caller's order, the sort-then-scan returns
// ordinal-sorted order.
//
// Both strategies hinge on the same containment rule: "/a/b/ca" is not a subfolder of
// "/a/b/c" even though it shares that raw string prefix, so a folder lies inside
// another only where the separator follows that prefix.
//
// That rule and the separator are the filesystem's (Domain/Computing/Filesystem), and both arms
// ask it of NamePath<FolderPaths>, which reads the separator in place instead of building
// "<folder>/" (ARCHITECTURE §17.5). What they differ in is which pairs they ask about.
[LeetCodeQuestion("remove-sub-folders-from-the-filesystem", LeetCodeAnswerOrder.AnyOrder)]
internal static class RemoveSubFoldersFromTheFilesystemSolution
{
    // The textbook answer: for every folder, scan every other folder and ask whether
    // it is an ancestor - O(n^2) containment tests, no ordering assumed and no
    // structure from this repo involved. This is the arm the sort-then-scan below has
    // to justify itself against.
    public static List<string> RemoveSubfoldersByPairwisePrefixCheck(string[] folders)
    {
        var kept = new List<string>();

        for (var i = 0; i < folders.Length; i++)
        {
            if (!IsSubfolderOfAny(folders, i))
            {
                kept.Add(folders[i]);
            }
        }

        return kept;
    }

    private static bool IsSubfolderOfAny(string[] folders, int index)
    {
        for (var other = 0; other < folders.Length; other++)
        {
            if (other != index &&
                new NamePath<FolderPaths>(folders[other]).HasInside(folders[index]))
            {
                return true;
            }
        }

        return false;
    }

    // Sorting ordinally puts every folder immediately after its own ancestors, so a
    // single linear scan only ever has to compare against the last folder it kept.
    // The sort is this repo's own MergeSort, ordinal-compared so the result never
    // depends on the current culture.
    //
    // The sort runs on a copy: a strategy that reordered the caller's array would make
    // the two arms non-interchangeable on the same input (the ArrayPartitionBenchmarks
    // precedent, moved inside the strategy where it belongs).
    public static List<string> RemoveSubfoldersByMergeSortThenScan(string[] folders)
    {
        var sorted = MergeSort.SortedCopy(folders, StringComparer.Ordinal);

        var kept = new List<string>();
        string? lastKept = null;

        foreach (var folder in sorted)
        {
            if (lastKept is null || !new NamePath<FolderPaths>(lastKept).HasInside(folder))
            {
                kept.Add(folder);
                lastKept = folder;
            }
        }

        return kept;
    }
}
