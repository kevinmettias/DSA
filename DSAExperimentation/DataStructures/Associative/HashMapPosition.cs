namespace DSAExperimentation.DataStructures.Associative;

// A place in a walk over a HashMap's live entries, as a plain value (program B, C1: resumable access,
// option (b)). The live enumerator is a ref struct, so it cannot be kept in a heap frame or a field; its
// whole state is three ints - the storage's version when the walk began, the next bucket, the current
// entry - and this is that state on its own, with a fourth, the scope of the map it belongs to. A walk stores the position wherever it likes (a traversal
// frame in an array, a field) and resumes it with HashMap.TryAdvance, which reads the map as it is then.
//
// Its lifetime is the live view's: a position stays good until the map's keys change; resuming it after a
// key was added or removed throws InvalidOperationException, as the enumerator's next step would. Copies
// are independent: two copies of one position advance separately. A position is scoped to the map that
// started it (program B, B2): it carries the map's scope id, and HashMap.TryAdvance refuses one started
// on another map, which would otherwise walk the wrong storage. A walk starts from StartPosition; the
// default position belongs to no map and is refused.
/// <summary>A resumable place in a walk over a hash map's live entries; a plain value that can be stored anywhere.</summary>
public struct HashMapPosition
{
    internal HashMapPosition(int scope, int version)
    {
        Scope = scope;
        Version = version;
        NextBucket = 0;
        EntryPlusOne = 0;
    }

    // The scope id of the map that started the position; 0 for the live enumerator's own, never checked.
    internal int Scope { get; }

    // The storage's version when the walk began.
    internal int Version { get; }

    // The bucket whose chain the walk reads next once the current chain ends.
    internal int NextBucket { get; set; }

    // The current entry's index plus one, so the default value is "no entry yet".
    internal int EntryPlusOne { get; set; }
}
