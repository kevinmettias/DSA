namespace DSAExperimentation.Learning.Specializations;

/// <summary>A piece of C# with how tightly it binds, to know where brackets are needed.</summary>
/// <param name="Text">The code.</param>
/// <param name="Binding">2 for a name or a call, 1 for a product, 0 for a sum.</param>
internal readonly record struct WrittenPart(string Text, int Binding)
{
    /// <summary>The code, in brackets when it binds more loosely than asked.</summary>
    public string For(int binding) => Binding >= binding ? Text : $"({Text})";
}

/// <summary>How the operations of a semiring are written in C#.</summary>
/// <param name="Zero">"No way".</param>
/// <param name="One">"The empty way".</param>
/// <param name="Add">Chooses between two ways, or adds them up.</param>
/// <param name="Multiply">Extends one way by another.</param>
internal sealed record SemiringWords(string Zero, string One, Func<WrittenPart, WrittenPart, WrittenPart> Add, Func<WrittenPart, WrittenPart, WrittenPart> Multiply)
{
    private const int Call = 2;

    /// <summary>Whatever semiring the caller names.</summary>
    public static SemiringWords Open { get; } = new("TSemiring.Zero", "TSemiring.One", Calling("TSemiring.Add"), Calling("TSemiring.Multiply"));

    /// <summary>PlusTimes over int.</summary>
    public static SemiringWords PlusTimes { get; } = new("0", "1", Sum, (left, right) => new($"{left.For(1)} * {right.For(Call)}", 1));

    /// <summary>MaxPlus over int, where no sum leaves the type.</summary>
    public static SemiringWords MaxPlus { get; } = new("int.MinValue", "0", Calling("Math.Max"), Sum);

    /// <summary>MinPlus over int, where no sum leaves the type.</summary>
    public static SemiringWords MinPlus { get; } = new("int.MaxValue", "0", Calling("Math.Min"), Sum);

    private static WrittenPart Sum(WrittenPart left, WrittenPart right) => new($"{left.For(0)} + {right.For(0)}", 0);

    private static Func<WrittenPart, WrittenPart, WrittenPart> Calling(string function) => (left, right) => new($"{function}({left.Text}, {right.Text})", Call);
}
