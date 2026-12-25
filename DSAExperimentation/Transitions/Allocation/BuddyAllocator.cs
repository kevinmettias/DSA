namespace DSAExperimentation.Transitions.Allocation;

/// <summary>A power-of-two buddy allocator with splitting and coalescing.</summary>
public sealed class BuddyAllocator
{
    private readonly Dictionary<int, SortedSet<int>> _freeBySize = [];
    private readonly Dictionary<int, int> _allocated = [];
    private readonly int _totalSize;

    /// <summary>Creates a buddy allocator over a power-of-two address space.</summary>
    /// <param name="totalSize">The total size, a positive power of two.</param>
    public BuddyAllocator(int totalSize)
    {
        if (totalSize <= 0 || (totalSize & (totalSize - 1)) != 0)
        {
            throw new ArgumentOutOfRangeException(nameof(totalSize));
        }

        _totalSize = totalSize;
        _freeBySize[totalSize] = [0];
    }

    /// <summary>The number of allocated blocks.</summary>
    public int AllocatedCount => _allocated.Count;

    /// <summary>Allocates a block at least the requested size rounded to a power of two.</summary>
    /// <param name="size">The requested size, positive.</param>
    /// <param name="start">The allocated block start.</param>
    /// <returns>True when a block was found.</returns>
    public bool TryAllocate(int size, out int start)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(size);
        var blockSize = NextPowerOfTwo(size);

        if (blockSize > _totalSize)
        {
            start = 0;
            return false;
        }

        if (!_freeBySize.TryGetValue(blockSize, out var free) || free.Count == 0)
        {
            var larger = blockSize * 2;

            while (larger <= _totalSize)
            {
                if (_freeBySize.TryGetValue(larger, out var largerFree) && largerFree.Count > 0)
                {
                    break;
                }

                larger *= 2;
            }

            if (larger > _totalSize)
            {
                start = 0;
                return false;
            }

            var source = _freeBySize[larger];
            var blockStart = source.Min;
            source.Remove(blockStart);

            while (larger > blockSize)
            {
                larger /= 2;
                var right = blockStart + larger;

                if (!_freeBySize.TryGetValue(larger, out var splitFree))
                {
                    splitFree = [];
                    _freeBySize[larger] = splitFree;
                }

                splitFree.Add(right);
            }

            if (!_freeBySize.TryGetValue(blockSize, out free))
            {
                free = [];
                _freeBySize[blockSize] = free;
            }

            free.Add(blockStart);
        }

        start = _freeBySize[blockSize].Min;
        _freeBySize[blockSize].Remove(start);
        _allocated[start] = blockSize;
        return true;
    }

    /// <summary>Releases a block and coalesces it with free buddies.</summary>
    /// <param name="start">The block start returned by TryAllocate.</param>
    /// <returns>True when the block was allocated.</returns>
    public bool Release(int start)
    {
        if (!_allocated.Remove(start, out var size))
        {
            return false;
        }

        while (size < _totalSize)
        {
            var buddy = start ^ size;

            if (!_freeBySize.TryGetValue(size, out var free) || !free.Remove(buddy))
            {
                break;
            }

            start = Math.Min(start, buddy);
            size *= 2;
        }

        if (!_freeBySize.TryGetValue(size, out var destination))
        {
            destination = [];
            _freeBySize[size] = destination;
        }

        destination.Add(start);
        return true;
    }

    private static int NextPowerOfTwo(int size)
    {
        var power = 1;

        while (power < size)
        {
            power <<= 1;
        }

        return power;
    }
}

/// <summary>A segregated free-list allocator returning blocks from the smallest fitting size class.</summary>
public sealed class SegregatedFreeListAllocator
{
    private readonly int[] _classSizes;
    private readonly Stack<int>[] _freeBlocks;
    private readonly Dictionary<int, int> _allocatedClass = [];

    /// <summary>Builds segregated lists for ascending class sizes.</summary>
    /// <param name="classSizes">The ascending size classes.</param>
    /// <param name="blocksPerClass">The initial blocks per class.</param>
    public SegregatedFreeListAllocator(IReadOnlyList<int> classSizes, int blocksPerClass = 4)
    {
        ArgumentNullException.ThrowIfNull(classSizes);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(blocksPerClass);
        _classSizes = [.. classSizes.Order()];
        _freeBlocks = new Stack<int>[_classSizes.Length];

        for (var sizeClass = 0; sizeClass < _classSizes.Length; sizeClass++)
        {
            _freeBlocks[sizeClass] = [];
            var baseAddress = (sizeClass + 1) * 1000;

            for (var block = 0; block < blocksPerClass; block++)
            {
                _freeBlocks[sizeClass].Push(baseAddress + block);
            }
        }
    }

    /// <summary>The size class index selected for a request.</summary>
    /// <param name="requestSize">The requested size.</param>
    /// <returns>The class index, or -1 when no class fits.</returns>
    public int ClassOf(int requestSize)
    {
        for (var index = 0; index < _classSizes.Length; index++)
        {
            if (_classSizes[index] >= requestSize)
            {
                return index;
            }
        }

        return -1;
    }

    /// <summary>Allocates a block from the smallest fitting class.</summary>
    /// <param name="requestSize">The requested size.</param>
    /// <param name="block">The allocated block address.</param>
    /// <returns>True when a block was allocated.</returns>
    public bool TryAllocate(int requestSize, out int block)
    {
        var sizeClass = ClassOf(requestSize);

        if (sizeClass < 0 || _freeBlocks[sizeClass].Count == 0)
        {
            block = 0;
            return false;
        }

        block = _freeBlocks[sizeClass].Pop();
        _allocatedClass[block] = sizeClass;
        return true;
    }

    /// <summary>Releases a block back to its size class.</summary>
    /// <param name="block">The block address.</param>
    /// <returns>True when the block was allocated.</returns>
    public bool Release(int block)
    {
        if (!_allocatedClass.Remove(block, out var sizeClass))
        {
            return false;
        }

        _freeBlocks[sizeClass].Push(block);
        return true;
    }
}
