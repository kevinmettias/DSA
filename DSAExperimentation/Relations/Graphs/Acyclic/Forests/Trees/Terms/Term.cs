namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Terms;

/// <summary>An immutable first-order term: a symbol applied to argument terms.</summary>
public sealed class Term : IEquatable<Term>
{
    /// <summary>Builds a term with the given symbol and arguments.</summary>
    /// <param name="symbol">The function or variable symbol.</param>
    /// <param name="arguments">The argument terms.</param>
    public Term(string symbol, IReadOnlyList<Term> arguments)
    {
        ArgumentNullException.ThrowIfNull(symbol);
        ArgumentNullException.ThrowIfNull(arguments);
        Symbol = symbol;
        Arguments = [.. arguments];
    }

    /// <summary>The symbol; variable symbols start with '?'.</summary>
    public string Symbol { get; }

    /// <summary>The argument terms.</summary>
    public IReadOnlyList<Term> Arguments { get; }

    /// <summary>Whether this is a variable term.</summary>
    public bool IsVariable => Symbol.StartsWith('?') && Arguments.Count == 0;

    /// <summary>A variable term.</summary>
    /// <param name="name">The variable name without the leading '?'.</param>
    /// <returns>The variable term.</returns>
    public static Term Variable(string name) => new(name.StartsWith('?') ? name : $"?{name}", []);

    /// <summary>A constant term.</summary>
    /// <param name="name">The constant symbol.</param>
    /// <returns>The constant term.</returns>
    public static Term Constant(string name) => new(name, []);

    /// <summary>A function application term.</summary>
    /// <param name="name">The function symbol.</param>
    /// <param name="arguments">The arguments.</param>
    /// <returns>The application term.</returns>
    public static Term Function(string name, params Term[] arguments) => new(name, arguments);

    /// <inheritdoc/>
    public bool Equals(Term? other) =>
        other is not null
        && Symbol == other.Symbol
        && Arguments.Count == other.Arguments.Count
        && Arguments.SequenceEqual(other.Arguments);

    /// <inheritdoc/>
    public override bool Equals(object? obj) => obj is Term other && Equals(other);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(Symbol, StringComparer.Ordinal);

        foreach (var argument in Arguments)
        {
            hash.Add(argument);
        }

        return hash.ToHashCode();
    }

    /// <inheritdoc/>
    public override string ToString() =>
        Arguments.Count == 0 ? Symbol : $"{Symbol}({string.Join(",", Arguments)})";
}
