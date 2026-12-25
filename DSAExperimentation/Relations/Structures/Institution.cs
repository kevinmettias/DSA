using DSAExperimentation.Relations.Graphs.Categories;
using DSAExperimentation.Relations.Orders.Ordinals;

namespace DSAExperimentation.Relations.Structures;

/// <summary>
/// An institution: a signature category (U3), a sentence translation functor, a model reduction
/// functor and a satisfaction relation obeying the satisfaction condition
/// M' ⊨ Sen(φ)(e) iff Mod(φ)(M') ⊨ e.
/// </summary>
/// <typeparam name="TCategory">The signature category witness.</typeparam>
/// <typeparam name="TSignature">The signature object type.</typeparam>
/// <typeparam name="TMorphism">The signature morphism type.</typeparam>
/// <typeparam name="TSentence">The sentence type.</typeparam>
/// <typeparam name="TModel">The model type.</typeparam>
public interface IInstitution<TCategory, TSignature, TMorphism, TSentence, TModel>
    where TCategory : struct, ICategory<TSignature, TMorphism>
{
    /// <summary>Translates a sentence along a signature morphism.</summary>
    /// <param name="morphism">The signature morphism.</param>
    /// <param name="sentence">The sentence.</param>
    /// <returns>The translated sentence.</returns>
    static abstract TSentence Translate(TMorphism morphism, TSentence sentence);

    /// <summary>Reduces a target model to a source model along a signature morphism.</summary>
    /// <param name="morphism">The signature morphism.</param>
    /// <param name="model">The target model.</param>
    /// <returns>The reduced source model.</returns>
    static abstract TModel Reduce(TMorphism morphism, TModel model);

    /// <summary>The satisfaction relation between a model and a sentence.</summary>
    /// <param name="signature">The signature.</param>
    /// <param name="model">The model.</param>
    /// <param name="sentence">The sentence.</param>
    /// <returns>True when the model satisfies the sentence.</returns>
    static abstract bool Satisfies(TSignature signature, TModel model, TSentence sentence);
}

/// <summary>A finite propositional signature listing its atom names.</summary>
/// <param name="symbols">The atom names.</param>
public sealed class PropositionalSignature(IReadOnlyList<string> symbols)
{
    /// <summary>The atom names.</summary>
    public IReadOnlyList<string> Symbols { get; } = [.. symbols];
}

/// <summary>A signature morphism mapping source atoms to target atoms.</summary>
/// <param name="source">The source signature.</param>
/// <param name="target">The target signature.</param>
/// <param name="map">The atom translation.</param>
public sealed class PropositionalMorphism(
    PropositionalSignature source,
    PropositionalSignature target,
    IReadOnlyDictionary<string, string> map)
{
    /// <summary>The source signature.</summary>
    public PropositionalSignature Source { get; } = source;

    /// <summary>The target signature.</summary>
    public PropositionalSignature Target { get; } = target;

    /// <summary>The atom translation.</summary>
    public IReadOnlyDictionary<string, string> Map { get; } = map;
}

/// <summary>The category of finite propositional signatures and atom morphisms.</summary>
public readonly struct PropositionalSignatureCategory : ICategory<PropositionalSignature, PropositionalMorphism>
{
    /// <inheritdoc/>
    public static PropositionalSignature Source(PropositionalMorphism morphism) => morphism.Source;

    /// <inheritdoc/>
    public static PropositionalSignature Target(PropositionalMorphism morphism) => morphism.Target;

    /// <inheritdoc/>
    public static PropositionalMorphism Identity(PropositionalSignature signature) =>
        new(signature, signature, signature.Symbols.ToDictionary(symbol => symbol, symbol => symbol, StringComparer.Ordinal));

    /// <inheritdoc/>
    public static PropositionalMorphism Compose(PropositionalMorphism after, PropositionalMorphism before) =>
        new(
            before.Source,
            after.Target,
            before.Map.ToDictionary(
                pair => pair.Key,
                pair => after.Map[pair.Value],
                StringComparer.Ordinal));
}

/// <summary>A finite propositional model: the set of atoms that hold.</summary>
/// <param name="trueAtoms">The true atom names.</param>
public sealed class PropositionalModel(IReadOnlySet<string> trueAtoms)
{
    /// <summary>The true atom names.</summary>
    public IReadOnlySet<string> TrueAtoms { get; } = new HashSet<string>(trueAtoms, StringComparer.Ordinal);
}

/// <summary>The atomic propositional institution over finite signatures.</summary>
public readonly struct PropositionalInstitution
    : IInstitution<PropositionalSignatureCategory, PropositionalSignature, PropositionalMorphism, string, PropositionalModel>
{
    /// <inheritdoc/>
    public static string Translate(PropositionalMorphism morphism, string sentence) =>
        morphism.Map.TryGetValue(sentence, out var image) ? image : sentence;

    /// <inheritdoc/>
    public static PropositionalModel Reduce(PropositionalMorphism morphism, PropositionalModel model)
    {
        var atoms = new HashSet<string>(StringComparer.Ordinal);

        foreach (var symbol in morphism.Source.Symbols)
        {
            if (model.TrueAtoms.Contains(morphism.Map[symbol]))
            {
                atoms.Add(symbol);
            }
        }

        return new PropositionalModel(atoms);
    }

    /// <inheritdoc/>
    public static bool Satisfies(
        PropositionalSignature signature,
        PropositionalModel model,
        string sentence) => model.TrueAtoms.Contains(sentence);
}
