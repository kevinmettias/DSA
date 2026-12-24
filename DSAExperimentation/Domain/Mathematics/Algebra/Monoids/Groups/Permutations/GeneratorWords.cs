namespace DSAExperimentation.Domain.Mathematics.Algebra.Monoids.Groups.Permutations;

// Writes a group's elements as products of its generators, which is what solving a permutation puzzle
// is: the generators are its moves and the arrangement in hand the element to undo. StabilizerChain says
// whether an element belongs to the group and how large the group is, but its representatives are
// products of products, whose words would run to millions of letters. This keeps the same tables with a
// word beside each representative, and finds short ones (Minkwitz, "An algorithm for solving the
// factorization problem in permutation groups", 1998):
//
//   every word in the generators, shortest first, is sifted through the tables, and at each level it
//   either supplies a representative that was missing or replaces one whose word is longer;
//   products of two representatives of a level are sifted in the same way, since they fix the same
//   points and may be shorter;
//   an image no word has reached yet is reached by following a representative with one from a deeper
//   level, which moves the image and leaves the level's own points alone.
//
// The chain's orbit sizes say when every representative has been found, and from then on every element
// has a word: one representative a level, read from the last level to the first. Each further round of
// shortening makes the words shorter. They are not the shortest: finding those is hard in general.
/// <summary>Writes the elements of a permutation group as words in its generators.</summary>
public sealed class GeneratorWords
{
    private const int WordsPerRound = 2_000;
    private const int FirstLimit = 8;

    private readonly int _degree;
    private readonly int _generatorCount;

    // Each generator, then each generator's inverse: letter i + _generatorCount undoes letter i.
    private readonly Permutation[] _letters;

    // [k][j]: an element fixing every point below k and sending k to j, with its word.
    private readonly Representative?[][] _table;
    private int _missing;

    /// <summary>Finds a word for every representative of the group's stabilizer chain.</summary>
    /// <param name="degree">How many points the permutations move, one or more.</param>
    /// <param name="generators">The generators, each of that degree, at least one.</param>
    /// <param name="rounds">How many rounds of shortening to make at least, 0 or more; more give shorter words, and finding every word may take some itself.</param>
    /// <exception cref="ArgumentException">There is no generator, or a generator's degree differs.</exception>
    public GeneratorWords(int degree, IReadOnlyList<Permutation> generators, int rounds)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(rounds);
        ArgumentOutOfRangeException.ThrowIfZero(generators.Count);
        var orbitSizes = new StabilizerChain(degree, generators).OrbitSizes;
        _degree = degree;
        _generatorCount = generators.Count;
        _letters = [.. generators, .. generators.Select(generator => generator.Inverse())];
        _table = new Representative?[degree][];
        _missing = orbitSizes.Sum() - degree;

        for (var level = 0; level < degree; level++)
        {
            var identity = Permutation.Identity(degree);
            _table[level] = new Representative?[degree];
            _table[level][level] = new(identity, identity, []);
        }

        Fill(rounds);
    }

    /// <summary>Writes an element as a word in the generators.</summary>
    /// <param name="element">The element, of the group's degree.</param>
    /// <param name="word">The letters, the first applied first, whose product is the element; empty when it is not in the group.</param>
    /// <returns>Whether the element belongs to the group.</returns>
    public bool TryWrite(Permutation element, out GeneratorStep[] word)
    {
        word = [];

        if (element.Degree != _degree)
        {
            return false;
        }

        var parts = new List<int[]>();

        for (var level = 0; level < _degree; level++)
        {
            if (_table[level][element.Apply(level)] is not { } representative)
            {
                return false;
            }

            if (representative.Word.Length > 0)
            {
                parts.Add(representative.Word);
                element = representative.Inverse.After(element);
            }
        }

        // The element is the first level's representative after the second's and so on, so the deepest
        // level's word comes first.
        parts.Reverse();
        word = [.. parts.Aggregate(Array.Empty<int>(), Join).Select(letter => new GeneratorStep(letter % _generatorCount, letter >= _generatorCount))];
        return true;
    }

    private void Fill(int rounds)
    {
        var limit = FirstLimit;
        var number = 1L;

        for (var round = 0; round < rounds || _missing > 0; round++)
        {
            for (var word = 0; word < WordsPerRound; word++)
            {
                SiftWord(number++, limit);
            }

            Shorten(limit);

            if (_missing > 0)
            {
                ReachMissingImages();
            }

            limit += (limit >> 2) + 1;
        }
    }

    // The words in length order, numbered as numerals in the letters with no zero digit.
    private void SiftWord(long number, int limit)
    {
        var letters = new List<int>();
        var product = Permutation.Identity(_degree);

        for (var rest = number; rest > 0; rest = (rest - 1) / _letters.Length)
        {
            var letter = (int)((rest - 1) % _letters.Length);
            letters.Add(letter);
            product = _letters[letter].After(product);
        }

        Sift(0, product, letters.Aggregate(Array.Empty<int>(), (word, letter) => Join(word, [letter])), limit);
    }

    private void Shorten(int limit)
    {
        for (var level = 0; level < _degree; level++)
        {
            var known = _table[level].OfType<Representative>().Where(representative => representative.Word.Length > 0).ToArray();

            foreach (var first in known)
            {
                foreach (var second in known)
                {
                    Sift(level, second.Element.After(first.Element), Join(first.Word, second.Word), limit);
                }
            }
        }
    }

    private void ReachMissingImages()
    {
        for (var level = _degree - 1; level >= 0; level--)
        {
            var deeper = _table[level..].SelectMany(row => row.OfType<Representative>()).Where(representative => representative.Word.Length > 0).ToArray();
            var reached = new Queue<Representative>(_table[level].OfType<Representative>());

            while (reached.TryDequeue(out var representative))
            {
                foreach (var next in deeper)
                {
                    var element = next.Element.After(representative.Element);

                    if (_table[level][element.Apply(level)] is null)
                    {
                        var added = new Representative(element, element.Inverse(), Join(representative.Word, next.Word));
                        Add(level, added);
                        reached.Enqueue(added);
                    }
                }
            }
        }
    }

    // Takes an element that fixes every point below a level down the tables, leaving it wherever it is
    // missing or shorter than what is there and going on with what is left of it.
    private void Sift(int fromLevel, Permutation element, int[] word, int limit)
    {
        for (var level = fromLevel; level < _degree && word.Length <= limit; level++)
        {
            var image = element.Apply(level);

            if (image == level)
            {
                continue;
            }

            var known = _table[level][image];

            if (known is null || word.Length < known.Word.Length)
            {
                var inverse = element.Inverse();
                Add(level, new(element, inverse, word));
                AddIfShorter(level, new(inverse, element, Invert(word)));
            }

            if (known is null)
            {
                return;
            }

            element = known.Inverse.After(element);
            word = Join(word, Invert(known.Word));
        }
    }

    private void AddIfShorter(int level, Representative representative)
    {
        if (_table[level][representative.Element.Apply(level)] is not { } known || representative.Word.Length < known.Word.Length)
        {
            Add(level, representative);
        }
    }

    private void Add(int level, Representative representative)
    {
        ref var place = ref _table[level][representative.Element.Apply(level)];
        _missing -= place is null ? 1 : 0;
        place = representative;
    }

    private int[] Invert(int[] word)
    {
        var inverse = new int[word.Length];

        for (var index = 0; index < word.Length; index++)
        {
            inverse[word.Length - 1 - index] = Undoing(word[index]);
        }

        return inverse;
    }

    // One word after another, letters that undo each other where they meet dropped.
    private int[] Join(int[] first, int[] second)
    {
        var dropped = 0;

        while (dropped < first.Length && dropped < second.Length && first[^(dropped + 1)] == Undoing(second[dropped]))
        {
            dropped++;
        }

        return [.. first.AsSpan(0, first.Length - dropped), .. second.AsSpan(dropped)];
    }

    private int Undoing(int letter) => letter < _generatorCount ? letter + _generatorCount : letter - _generatorCount;

    private sealed record Representative(Permutation Element, Permutation Inverse, int[] Word);
}
