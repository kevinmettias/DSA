namespace DSAExperimentation.Domain.Mathematics.Relation;

/// <summary>Formal concept analysis over a finite binary context.</summary>
public sealed class FormalContext
{
    private readonly int[] _objectAttributes;
    private readonly int _attributeCount;
    private readonly int _allAttributes;

    /// <summary>Creates a context from per-object attribute bitmasks.</summary>
    /// <param name="objectCount">The number of objects.</param>
    /// <param name="attributeCount">The number of attributes.</param>
    /// <param name="objectAttributeMasks">One attribute bitmask per object.</param>
    public FormalContext(int objectCount, int attributeCount, IReadOnlyList<int> objectAttributeMasks)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(objectCount);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(attributeCount);
        if (objectCount > 20 || attributeCount > 20)
        {
            throw new ArgumentOutOfRangeException(nameof(objectCount), "The finite witness supports at most 20 objects and attributes.");
        }

        ArgumentNullException.ThrowIfNull(objectAttributeMasks);
        if (objectAttributeMasks.Count != objectCount)
        {
            throw new ArgumentException("One mask is needed per object.", nameof(objectAttributeMasks));
        }

        _attributeCount = attributeCount;
        _allAttributes = (1 << attributeCount) - 1;
        _objectAttributes = [.. objectAttributeMasks];
    }

    /// <summary>The number of objects in the context.</summary>
    public int ObjectCount => _objectAttributes.Length;

    /// <summary>The number of attributes in the context.</summary>
    public int AttributeCount => _attributeCount;

    /// <summary>Derives the attributes common to every object in the given extent.</summary>
    /// <param name="objectMask">A bitmask of objects.</param>
    /// <returns>The common-attribute bitmask.</returns>
    public int DerivedAttributes(int objectMask)
    {
        var result = _allAttributes;
        var any = false;
        for (var obj = 0; obj < _objectAttributes.Length; obj++)
        {
            if ((objectMask & (1 << obj)) != 0)
            {
                result &= _objectAttributes[obj];
                any = true;
            }
        }

        return any ? result : _allAttributes;
    }

    /// <summary>Derives the objects having every attribute in the given intent.</summary>
    /// <param name="attributeMask">A bitmask of attributes.</param>
    /// <returns>The object bitmask.</returns>
    public int DerivedObjects(int attributeMask)
    {
        var result = 0;
        for (var obj = 0; obj < _objectAttributes.Length; obj++)
        {
            if ((_objectAttributes[obj] & attributeMask) == attributeMask)
            {
                result |= 1 << obj;
            }
        }

        return result;
    }

    /// <summary>Applies the Galois closure to an object set.</summary>
    /// <param name="objectMask">The object bitmask.</param>
    /// <returns>The closed object bitmask.</returns>
    public int Close(int objectMask) => DerivedObjects(DerivedAttributes(objectMask));

    /// <summary>Enumerates all formal concepts as (extent, intent) bitmask pairs.</summary>
    /// <returns>The formal concepts.</returns>
    public IReadOnlyList<(int Extent, int Intent)> Concepts()
    {
        var seen = new HashSet<(int, int)>();
        var concepts = new List<(int Extent, int Intent)>();
        for (var attributeMask = 0; attributeMask <= _allAttributes; attributeMask++)
        {
            var extent = DerivedObjects(attributeMask);
            var intent = DerivedAttributes(extent);
            if (seen.Add((extent, intent)))
            {
                concepts.Add((extent, intent));
            }
        }

        return concepts;
    }
}
