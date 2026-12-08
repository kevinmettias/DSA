namespace DSAExperimentation.DataStructures.Associative;

// A place in a walk over a HashMap's live entries, as a plain value (program B, C1: resumable access,
// option (b)). The live enumerator is a ref struct, so it cannot be kept in a heap frame or a field; its
// whole state is three ints - the storage's version when the walk began, the next bucket, the current
// entry - and this is that state on its own. A walk stores the position wherever it likes (a traversal
// frame in an array, a field) and resumes it with HashMap.TryAdvance, which reads the map as it is then.
//
// Its lifetime is the live view's: a position stays good until the map's keys change; resuming it after a
// key was added or removed throws InvalidOperationException, as the enumerator's next step would. Copies
// are independent: two copies of one position advance separately. HashMap.StartPosition makes the
// position before the first entry; the default value is that position only for a map whose keys never
// changed, so a walk starts from StartPosition.
/// <summary>A resumable place in a walk over a hash map's live entries; a plain value that can be stored anywhere.</summary>
public struct HashMapPosition
{
    internal HashMapPosition(int version)
    {
        Version = version;
        NextBucket = 0;
        EntryPlusOne = 0;
    }

    // The storage's version when the walk began.
    internal int Version { get; }

    // The bucket whose chain the walk reads next once the current chain ends.
    internal int NextBucket { get; set; }

    // The current entry's index plus one, so the default value is "no entry yet".
    internal int EntryPlusOne { get; set; }
}
