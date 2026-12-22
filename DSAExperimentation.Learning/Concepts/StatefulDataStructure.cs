using DSAExperimentation.Learning.Model;

namespace DSAExperimentation.Learning.Concepts;

// Stateful data-structure operations: one of the direct computations recorded beside the core concept families.
internal sealed record StatefulDataStructure : Concept
{
    public override string Title => "Stateful data-structure operations";

    public override IReadOnlyList<ConceptFamily> Families => [ConceptFamily.StructuredDataManipulation];

    public static Variation AtmDenominationWithdrawal { get; } = new()
    {
        Concept = typeof(StatefulDataStructure),
        Title = "ATM denomination withdrawal",
        Change = "available banknotes are tracked by denomination and withdrawals prefer larger notes while rolling back when exact change is impossible",
    };

    public static Variation ContiguousBlockAllocation { get; } = new()
    {
        Concept = typeof(StatefulDataStructure),
        Title = "Contiguous-block allocation",
        Change = "a linear memory array allocates the leftmost contiguous block of a requested size and frees blocks by id",
    };

    public static Variation DynamicSequenceBackingStore { get; } = new()
    {
        Concept = typeof(StatefulDataStructure),
        Title = "Dynamic sequence backing store",
        Change = "a growable sequence supports indexed get, add, and insert and remove operations while maintaining element order",
    };

    public static Variation FrequencyCountTracking { get; } = new()
    {
        Concept = typeof(StatefulDataStructure),
        Title = "Frequency-count tracking",
        Change = "value frequencies are tracked alongside frequency-of-frequency counts so add and existence queries inspect matching buckets",
    };

    public static Variation GridCellValueOperations { get; } = new()
    {
        Concept = typeof(StatefulDataStructure),
        Title = "Grid-cell value operations",
        Change = "cell values are stored by row and column in a map or array and adjacent cells are summed for update and sum queries",
    };

    public static Variation HistoryStackNavigation { get; } = new()
    {
        Concept = typeof(StatefulDataStructure),
        Title = "History stack navigation",
        Change = "browser history maintains a back stack and forward stack so visit, back, and forward move between visited pages",
    };

    public static Variation KeySetBackingStore { get; } = new()
    {
        Concept = typeof(StatefulDataStructure),
        Title = "Key-set backing store",
        Change = "presence is tracked in a compact keyed backing store with add, remove, and contains probing the stored keys",
    };

    public static Variation KeyValueMapBackingStore { get; } = new()
    {
        Concept = typeof(StatefulDataStructure),
        Title = "Key-value backing store",
        Change = "keys map to values in a backing store with put, get, and remove operations replacing or erasing entries",
    };

    public static Variation LazyFlipBitsetOperations { get; } = new()
    {
        Concept = typeof(StatefulDataStructure),
        Title = "Lazy-flip bitset operations",
        Change = "a fixed bitset supports set, clear, flip, and count operations, tracking an eager or lazy flip flag over stored bits",
    };

    public static Variation LinkedIndexRandomizedCollection { get; } = new()
    {
        Concept = typeof(StatefulDataStructure),
        Title = "Linked-index randomized collection",
        Change = "duplicate values map to index sets in an array, and removal swaps the last occurrence into the removed slot to keep uniform sampling",
    };

    // Querying an ordered list reports the searched value's current index and moves it to
    // the front, shifting later positions by one.
    public static Variation MoveToFrontList { get; } = new()
    {
        Concept = typeof(StatefulDataStructure),
        Title = "Move-to-front list",
        Change = "each query reports its value's current list index and then moves that value to the front, shifting intervening positions",
    };

    public static Variation NamedTableRowOperations { get; } = new()
    {
        Concept = typeof(StatefulDataStructure),
        Title = "Named-table row operations",
        Change = "named tables store inserted rows by id and answer select projections by scanning stored rows in insertion order",
    };

    public static Variation ParkingSlotCountTracking { get; } = new()
    {
        Concept = typeof(StatefulDataStructure),
        Title = "Parking-slot count tracking",
        Change = "available spots are tracked per car type so each arrival is accepted while its category has a remaining slot",
    };

    public static Variation PeekingIteratorBuffer { get; } = new()
    {
        Concept = typeof(StatefulDataStructure),
        Title = "Peeking-iterator buffer",
        Change = "an index cursor or one-element buffer caches the next element so peek returns it without consuming advance",
    };

    public static Variation PeriodicDiscountBilling { get; } = new()
    {
        Concept = typeof(StatefulDataStructure),
        Title = "Periodic-discount billing",
        Change = "each bill adds item prices looked up from a catalog, applying a percentage discount on every n-th order",
    };

    public static Variation PointFrequencyLookup { get; } = new()
    {
        Concept = typeof(StatefulDataStructure),
        Title = "Point-frequency lookup",
        Change = "points are counted by coordinates and queries enumerate square side lengths to count matching point quadruples",
    };

    public static Variation RingBufferDequeOperations { get; } = new()
    {
        Concept = typeof(StatefulDataStructure),
        Title = "Ring-buffer deque operations",
        Change = "a fixed-capacity ring buffer supports insertion and removal at both ends by advancing head and tail in opposite directions",
    };

    public static Variation RingBufferQueueOperations { get; } = new()
    {
        Concept = typeof(StatefulDataStructure),
        Title = "Ring-buffer queue operations",
        Change = "a fixed-capacity ring buffer tracks head, tail, and count so enqueue, dequeue, front, and rear operate in constant time",
    };

    public static Variation RunLengthEncodedIterator { get; } = new()
    {
        Concept = typeof(StatefulDataStructure),
        Title = "Run-length-encoded iterator",
        Change = "encoded count-value pairs are consumed by decrementing the current run count and advancing to the next pair when exhausted",
    };

    public static Variation ShortUrlRegistryLookup { get; } = new()
    {
        Concept = typeof(StatefulDataStructure),
        Title = "Short-URL registry lookup",
        Change = "long URLs are mapped to generated short identifiers and stored in a list or map that decodes identifiers back to URLs",
    };

    public static Variation StackPrefixIncrementOperations { get; } = new()
    {
        Concept = typeof(StatefulDataStructure),
        Title = "Stack prefix-increment operations",
        Change = "a bounded stack supports push, pop, and incrementing the bottom k elements, draining or indexing a backing array to apply increments",
    };

    public static Variation SwapRemoveRandomizedSet { get; } = new()
    {
        Concept = typeof(StatefulDataStructure),
        Title = "Swap-remove randomized set",
        Change = "values map to array indices and removal swaps the last element into the removed slot, allowing uniform random selection by index",
    };

    public static Variation TextCursorEditOperations { get; } = new()
    {
        Concept = typeof(StatefulDataStructure),
        Title = "Text-cursor edit operations",
        Change = "a text buffer with a cursor supports insert, delete, and cursor movement by list or sequence operations around the cursor position",
    };

    public static Variation TimeWindowFrequencyQuery { get; } = new()
    {
        Concept = typeof(StatefulDataStructure),
        Title = "Time-window frequency query",
        Change = "tweet timestamps are stored per user and queries count entries falling within fixed-size time chunks of a range",
    };

    public static Variation TwoDequeMiddleOperations { get; } = new()
    {
        Concept = typeof(StatefulDataStructure),
        Title = "Two-deque middle operations",
        Change = "two deques split the sequence around its midpoint so front, middle, and back insertions and removals stay near constant time",
    };

    public static Variation TwoQueueStackOperations { get; } = new()
    {
        Concept = typeof(StatefulDataStructure),
        Title = "Two-queue stack operations",
        Change = "an incoming queue and auxiliary queue rotate elements so the most recently pushed item stays at the front for popping",
    };

    public static Variation TwoStackQueueOperations { get; } = new()
    {
        Concept = typeof(StatefulDataStructure),
        Title = "Two-stack queue operations",
        Change = "an input stack and output stack transfer elements when the output is empty, giving queue order from stack operations",
    };

    // Start and end events are sorted by coordinate and folded into a running prefix sum
    // whose high-water mark is the maximum simultaneous overlap.
    public static Variation EventSweepDeltaTotals { get; } = new()
    {
        Concept = typeof(StatefulDataStructure),
        Title = "Event-sweep delta totals",
        Change = "sorted coordinate events are accumulated as a running prefix sum whose high-water mark is the maximum simultaneous overlap",
    };

    // Dictionary words are transformed through a character mapping and tallied in a hash
    // table keyed by the transformed word, so match counts are one lookup per query.
    public static Variation MappedWordFrequencyIndex { get; } = new()
    {
        Concept = typeof(StatefulDataStructure),
        Title = "Mapped word frequency index",
        Change = "dictionary words are transformed through a character mapping and counted in a frequency table keyed by the transformed word",
    };
}
