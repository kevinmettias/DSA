using System.Globalization;
using System.Numerics;
using System.Text.RegularExpressions;

namespace DSAExperimentation.Learning.Corpus.Grading;

// An equation between whole numbers and named quantities, such as 2*e = 3*f, with +, -, * and brackets. It
// can be tried on any object that has the quantities.
internal sealed partial class StatedLaw
{
    private readonly Func<IReadOnlyDictionary<string, long>, BigInteger> _left;
    private readonly Func<IReadOnlyDictionary<string, long>, BigInteger> _right;

    private StatedLaw(string text, Reader reader)
    {
        Text = text;
        _left = reader.Sum();
        reader.Expect("=");
        _right = reader.Sum();
        reader.ExpectEnd();
        Names = reader.Names;
    }

    internal string Text { get; }

    // The quantities the law speaks of.
    internal IReadOnlySet<string> Names { get; }

    internal static StatedLaw Parse(string text) => new(text, new Reader(text));

    internal bool HoldsFor(IReadOnlyDictionary<string, long> quantities) => _left(quantities) == _right(quantities);

    // Whether the law holds for the object and for no other value of one quantity near its own, so that it
    // says what the quantity is and not only something true.
    internal bool Settles(string name, IReadOnlyDictionary<string, long> quantities)
    {
        const int Near = 3;

        return HoldsFor(quantities) && Enumerable.Range(-Near, (2 * Near) + 1).Where(step => step != 0)
            .All(step => !HoldsFor(new Dictionary<string, long>(quantities, StringComparer.Ordinal) { [name] = quantities[name] + step }));
    }

    [GeneratedRegex(@"\G\s*(?:(?<token>\d+|[a-z]\w*|[-+*()=])|(?<end>$))", RegexOptions.IgnoreCase)]
    private static partial Regex Token();

    // One method for each level of the grammar: a sum of products of factors.
    private sealed class Reader(string text)
    {
        private const string End = "";

        private readonly HashSet<string> _names = new(StringComparer.Ordinal);
        private readonly string[] _tokens = Split(text);
        private int _position;

        internal IReadOnlySet<string> Names => _names;

        private string Current => _tokens[_position];

        internal Func<IReadOnlyDictionary<string, long>, BigInteger> Sum()
        {
            var sum = Product();

            while (Current is "+" or "-")
            {
                var (before, isMinus) = (sum, Take() == "-");
                var next = Product();
                sum = isMinus ? values => before(values) - next(values) : values => before(values) + next(values);
            }

            return sum;
        }

        internal void Expect(string token)
        {
            if (Take() != token)
            {
                throw new FormatException($"'{text}' is no equation: '{token}' is missing.");
            }
        }

        internal void ExpectEnd()
        {
            if (Current != End)
            {
                throw new FormatException($"'{text}' is no equation: '{Current}' does not belong there.");
            }
        }

        private static string[] Split(string text)
        {
            var tokens = new List<string>();
            var match = Token().Match(text);

            while (match.Success && !match.Groups["end"].Success)
            {
                tokens.Add(match.Groups["token"].Value);
                match = match.NextMatch();
            }

            return match.Success
                ? [.. tokens, End]
                : throw new FormatException($"'{text}' is no equation: only numbers, names, +, -, *, = and brackets are.");
        }

        private Func<IReadOnlyDictionary<string, long>, BigInteger> Product()
        {
            var product = Factor();

            while (Current == "*")
            {
                Take();
                var (before, next) = (product, Factor());
                product = values => before(values) * next(values);
            }

            return product;
        }

        private Func<IReadOnlyDictionary<string, long>, BigInteger> Factor()
        {
            var token = Take();

            if (token == "-")
            {
                var negated = Factor();
                return values => -negated(values);
            }

            if (token == "(")
            {
                var inner = Sum();
                Expect(")");
                return inner;
            }

            if (token != End && char.IsAsciiDigit(token[0]))
            {
                var number = BigInteger.Parse(token, CultureInfo.InvariantCulture);
                return _ => number;
            }

            if (token != End && char.IsAsciiLetter(token[0]))
            {
                _names.Add(token);
                return values => values[token];
            }

            throw new FormatException($"'{text}' is no equation: a number or a name is missing{(token == End ? " at the end" : $" before '{token}'")}.");
        }

        private string Take() => Current == End ? End : _tokens[_position++];
    }
}
