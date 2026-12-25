using DSAExperimentation.DataStructures.Associative;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Search;
using DSAExperimentation.Relations.Graphs.Reducing;

namespace DSAExperimentation.LeetCode.Solutions.DesignMovieRentalSystem;

// LeetCode 1912. Design Movie Rental System: an instance API (search/rent/drop/
// report) rather than a pure function, so - as with DesignAuctionSystemSolution -
// "every strategy for the problem" (ARCHITECTURE.md 17.3) takes the form of two
// full classes behind the shared IMovieRentingSystem surface below, and the
// harnesses replay one call script against either of them.
//
// Both of LeetCode's queries are "the 5 cheapest, ties broken by shop (then by
// movie)", which is a total order on the tuple (Price, Shop[, Movie]) - and
// ValueTuple.CompareTo is already element-wise, so that ordering falls straight
// out of the default IComparable ordering of the tuple. What the two strategies
// disagree about is when the ordering is paid for: per query, or maintained.
[LeetCodeQuestion("design-movie-rental-system", LeetCodeAnswerOrder.AsWritten)]
internal static class DesignMovieRentalSystemSolution
{
    // Each strategy as LeetCode's constructor makes it, so the catalog harness can make the object its call
    // scripts run on (ARCHITECTURE 17.13).
    public static IMovieRentingSystem CreateBySortOnQuery(int shopCount, int[][] entries) => new MovieRentingSystemBySortOnQuery(shopCount, entries);

    public static IMovieRentingSystem CreateByBinarySearchTree(int shopCount, int[][] entries) => new MovieRentingSystemByBinarySearchTree(shopCount, entries);

    // LeetCode caps both search() and report() at five results.
    private const int ResultCap = 5;

    // The shared surface both strategies implement, so the test and benchmark
    // harnesses can replay one call script against either without restating it.
    internal interface IMovieRentingSystem
    {
        List<int> Search(int movie);

        void Rent(int shop, int movie);

        void Drop(int shop, int movie);

        List<List<int>> Report();
    }

    // The textbook answer: every (shop, movie, price) entry in one flat list plus a
    // set of the rented pairs, and each query filters and sorts that list from
    // scratch - O(m log m) per search() and per report(). Deliberately BCL-only,
    // no primitive from this repo; it is the arm the maintained-order strategy
    // below has to justify itself against.
    //
    // Pre-migration this arm lived in the benchmark and answered search() alone,
    // with no rent/drop/report at all - promoting it to the full LeetCode API is
    // what puts it under test.
    internal sealed class MovieRentingSystemBySortOnQuery : IMovieRentingSystem
    {
        private readonly List<(int Shop, int Movie, int Price)> _entries;
        private readonly HashSet<(int Shop, int Movie)> _rented = [];

        // shopCount is LeetCode's n, an upper bound on the shop ids; neither
        // strategy needs it, because both key off the ids the entries carry.
        public MovieRentingSystemBySortOnQuery(int shopCount, int[][] entries)
        {
            _ = shopCount;
            _entries = entries.Select(entry => (entry[0], entry[1], entry[2])).ToList();
        }

        public List<int> Search(int movie)
            => _entries
                .Where(entry => entry.Movie == movie && !_rented.Contains((entry.Shop, entry.Movie)))
                .OrderBy(entry => entry.Price)
                .ThenBy(entry => entry.Shop)
                .Take(ResultCap)
                .Select(entry => entry.Shop)
                .ToList();

        public void Rent(int shop, int movie) => _rented.Add((shop, movie));

        public void Drop(int shop, int movie) => _rented.Remove((shop, movie));

        public List<List<int>> Report()
            => _entries
                .Where(entry => _rented.Contains((entry.Shop, entry.Movie)))
                .OrderBy(entry => entry.Price)
                .ThenBy(entry => entry.Shop)
                .ThenBy(entry => entry.Movie)
                .Take(ResultCap)
                .Select(entry => new List<int> { entry.Shop, entry.Movie })
                .ToList();
    }

    // This repo's own BinarySearchTree, read by a Reduce in InOrderReduceOrder that
    // stops once it holds a query's five - the walk KthSmallestElementInABSTSolution
    // stops at the kth key with. One tree of (Price, Shop) per movie holds that movie's unrented copies
    // and a single tree of (Price, Shop, Movie) holds every rented copy, so both
    // queries are a prefix of an in-order walk and rent/drop just move one entry
    // between the two trees. Prices are recovered from a HashMap keyed by
    // (shop, movie).
    internal sealed class MovieRentingSystemByBinarySearchTree : IMovieRentingSystem
    {
        private readonly HashMap<(int Shop, int Movie), int> _priceOf;
        private readonly HashMap<int, BinarySearchTree<(int Price, int Shop)>> _unrentedByMovie = new();
        private readonly BinarySearchTree<(int Price, int Shop, int Movie)> _rented = new();

        public MovieRentingSystemByBinarySearchTree(int shopCount, int[][] entries)
            : this(shopCount, entries, EqualityComparer<(int Shop, int Movie)>.Default)
        {
        }

        // The comparer the price map files its pairs under, for a benchmark whose workload must be the
        // same in every process (ARCHITECTURE.md 21.5).
        public MovieRentingSystemByBinarySearchTree(
            int shopCount, int[][] entries, IEqualityComparer<(int Shop, int Movie)> comparer)
        {
            _ = shopCount;
            _priceOf = new HashMap<(int Shop, int Movie), int>(comparer);

            foreach (var entry in entries)
            {
                var (shop, movie, price) = (entry[0], entry[1], entry[2]);
                _priceOf.Set((shop, movie), price);
                UnrentedTreeFor(movie).Insert((price, shop));
            }
        }

        public List<int> Search(int movie)
        {
            var results = new List<int>();

            if (!_unrentedByMovie.TryGetValue(movie, out var tree))
            {
                return results;
            }

            foreach (var entry in CollectAscending(tree.Root, ResultCap))
            {
                results.Add(entry.Shop);
            }

            return results;
        }

        public void Rent(int shop, int movie)
        {
            _priceOf.TryGetValue((shop, movie), out var price);
            UnrentedTreeFor(movie).TryDelete((price, shop));
            _rented.Insert((price, shop, movie));
        }

        public void Drop(int shop, int movie)
        {
            _priceOf.TryGetValue((shop, movie), out var price);
            _rented.TryDelete((price, shop, movie));
            UnrentedTreeFor(movie).Insert((price, shop));
        }

        public List<List<int>> Report()
        {
            var results = new List<List<int>>();

            foreach (var entry in CollectAscending(_rented.Root, ResultCap))
            {
                results.Add([entry.Shop, entry.Movie]);
            }

            return results;
        }

        private BinarySearchTree<(int Price, int Shop)> UnrentedTreeFor(int movie)
        {
            if (!_unrentedByMovie.TryGetValue(movie, out var tree))
            {
                tree = new BinarySearchTree<(int, int)>();
                _unrentedByMovie.Set(movie, tree);
            }

            return tree;
        }
    }

    // In-order enters a BST's values in ascending order, so the first cap of them are
    // the answer, and the walk stops once it holds them.
    private static List<TValue> CollectAscending<TValue>(BinaryTreeNode<TValue>? root, int cap)
        where TValue : IComparable<TValue>
    {
        var prefix = new AscendingPrefix<TValue>([], cap);

        return Reduce.Tree<
            BinaryTreeNode<TValue>, BinaryTreeTopology<TValue>, BinaryTreeChildren<TValue>,
            InOrderReduceOrder<TValue>, FirstValues<TValue>, AscendingPrefix<TValue>>(root, prefix).Values;
    }

    // The values kept so far and how many the query wants.
    private readonly record struct AscendingPrefix<TValue>(List<TValue> Values, int Cap);

    // Keeps each value the walk enters, and is done once it holds the cap.
    private readonly struct FirstValues<TValue> : IReduceAlgebra<BinaryTreeNode<TValue>, AscendingPrefix<TValue>>
    {
        public static AscendingPrefix<TValue> Seed => default;

        public static bool StopsEarly => true;

        public static AscendingPrefix<TValue> Enter(AscendingPrefix<TValue> state, BinaryTreeNode<TValue> node, int depth)
        {
            state.Values.Add(node.Value);

            return state;
        }

        public static bool IsDone(AscendingPrefix<TValue> state) => state.Values.Count >= state.Cap;
    }
}
