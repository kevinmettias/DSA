namespace DSAExperimentation.Domain.Mathematics.Algebra.Representations;

// Each player gets a random bit and answers with a bit, and they win when the answers differ exactly if both got a
// one. A question is won with chance 1/2 plus half the correlation it asks for, so over the four questions the chance
// to win is 1/2 plus an eighth of the CHSH expression.
/// <summary>The CHSH nonlocal game.</summary>
public static class ChshGame
{
    /// <summary>The best chance to win with answers fixed in advance, by trying all 16 ways to fix them: 3/4.</summary>
    public static double ClassicalValue =>
        Enumerable.Range(0, 16).Max(answers => Enumerable.Range(0, 4).Count(question =>
        {
            var (first, second) = (question >> 1, question & 1);
            var different = ((answers >> first) & 1) != ((answers >> (2 + second)) & 1);
            return different == (first == 1 && second == 1);
        })) / 4.0;

    /// <summary>The best chance to win with a shared pair of qubits, cos²(π/8) = (2 + √2)/4.</summary>
    public static double QuantumValue => 0.5 + (TsirelsonBound.QuantumValue / 8.0);
}
