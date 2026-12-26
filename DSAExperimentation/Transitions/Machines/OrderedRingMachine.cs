using DSAExperimentation.Operations.Modules.Free;
using DSAExperimentation.Operations.Semirings.Rings;
using DSAExperimentation.Operations.Semirings.Rings.Polynomials;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Terms.Typing;
using DSAExperimentation.Values.Numbers.Fractions;
using Polynomials = DSAExperimentation.Operations.Modules.Free.CommutativeMonoidAlgebra<
    DSAExperimentation.Operations.Semirings.Rings.Polynomials.Monomial, DSAExperimentation.Values.Numbers.Fractions.Rational,
    DSAExperimentation.Operations.Semirings.Rings.Polynomials.Monomial, DSAExperimentation.Values.Numbers.Fractions.Rational>;
using PolynomialTerms = DSAExperimentation.Operations.Modules.Free.FreeModule<
    DSAExperimentation.Operations.Semirings.Rings.Polynomials.Monomial, DSAExperimentation.Values.Numbers.Fractions.Rational,
    DSAExperimentation.Values.Numbers.Fractions.Rational>;

namespace DSAExperimentation.Transitions.Machines;

/// <summary>One instruction of a machine whose registers hold numbers.</summary>
public abstract record RingInstruction
{
    /// <summary>Puts a constant into a register.</summary>
    /// <param name="Target">The register that is written.</param>
    /// <param name="Value">The constant.</param>
    public sealed record Load(int Target, Rational Value) : RingInstruction;

    /// <summary>Puts a sum into a register.</summary>
    /// <param name="Target">The register that is written.</param>
    /// <param name="Left">The register with one summand.</param>
    /// <param name="Right">The register with the other summand.</param>
    public sealed record Add(int Target, int Left, int Right) : RingInstruction;

    /// <summary>Puts a difference into a register.</summary>
    /// <param name="Target">The register that is written.</param>
    /// <param name="Left">The register with the minuend.</param>
    /// <param name="Right">The register with the subtrahend.</param>
    public sealed record Subtract(int Target, int Left, int Right) : RingInstruction;

    /// <summary>Puts a product into a register.</summary>
    /// <param name="Target">The register that is written.</param>
    /// <param name="Left">The register with one factor.</param>
    /// <param name="Right">The register with the other factor.</param>
    public sealed record Multiply(int Target, int Left, int Right) : RingInstruction;

    /// <summary>Goes on elsewhere in the program.</summary>
    /// <param name="Destination">The number of the next instruction.</param>
    public sealed record Jump(int Destination) : RingInstruction;

    /// <summary>Goes on elsewhere when a register is below 0, and with the next instruction when it is not.</summary>
    /// <param name="Register">The register that is tested.</param>
    /// <param name="Destination">The number of the next instruction if the register is below 0.</param>
    public sealed record JumpIfNegative(int Register, int Destination) : RingInstruction;

    /// <summary>Stops.</summary>
    /// <param name="Register">The register with the result.</param>
    public sealed record Halt(int Register) : RingInstruction;
}

/// <summary>One way through a program to its end.</summary>
/// <param name="Conditions">The polynomials in the inputs that were tested, and whether each was below 0.</param>
/// <param name="Output">The result as a polynomial in the inputs.</param>
public sealed record HaltingPath(
    IReadOnlyList<(FormalSum<Monomial, Rational> Tested, bool IsNegative)> Conditions, FormalSum<Monomial, Rational> Output)
{
    /// <summary>Says whether an input takes this way.</summary>
    /// <param name="inputs">The input numbers.</param>
    /// <returns>True when every test comes out as on this way.</returns>
    public bool IsTakenBy(IReadOnlyList<Rational> inputs) =>
        Conditions.All(condition => PolynomialValues<Rational, Rational>.At(condition.Tested, inputs).Sign < 0 == condition.IsNegative);
}

// The machine of Blum, Shub and Smale computes with the elements of an ordered ring as wholes: one step adds or multiplies
// two of them or asks whether one is below 0, whatever their digits. A run on real numbers cannot be carried out here,
// since a real number cannot be written down. What the machine does to real numbers can still be computed. On each way
// through the program every register is a fixed polynomial in the inputs, and the inputs that take the way are those that
// satisfy finitely many polynomial inequalities. The set on which a machine halts is therefore a union of countably many
// such sets, one for each way, and what is no such union, no machine of this kind can recognize.
/// <summary>A machine over an ordered ring: run on rational numbers, or followed for all real inputs at once.</summary>
public sealed class OrderedRingMachine
{
    private readonly IReadOnlyList<RingInstruction> _program;
    private readonly int _registerCount;

    /// <summary>Creates a machine.</summary>
    /// <param name="registerCount">The number of registers. The inputs come first, and the others start at 0.</param>
    /// <param name="program">The instructions, starting with the first.</param>
    public OrderedRingMachine(int registerCount, IReadOnlyList<RingInstruction> program)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(registerCount);
        ArgumentNullException.ThrowIfNull(program);
        _registerCount = registerCount;
        _program = program;
    }

    /// <summary>Runs the machine on rational numbers.</summary>
    /// <param name="inputs">The input numbers.</param>
    /// <param name="stepLimit">The number of steps after which to give up.</param>
    /// <returns>The result, or null when the machine has not halted by then.</returns>
    public Rational? Run(IReadOnlyList<Rational> inputs, int stepLimit)
    {
        var (registers, at) = (Start<Rational, Rational>(inputs), 0);
        for (var step = 0; step < stepLimit; step++)
        {
            switch (_program[at])
            {
                case RingInstruction.Halt halt:
                    return registers[halt.Register];
                case RingInstruction.JumpIfNegative jump:
                    at = registers[jump.Register].Sign < 0 ? jump.Destination : at + 1;
                    break;
                default:
                    at = CarryOut<Rational, Rational>(at, registers, value => value);
                    break;
            }
        }

        return null;
    }

    // The conditions of a way are not solved, so a way may be listed that no input takes, such as x < 0 and then x − 1 ≥ 0.
    // The number of ways is therefore no less than the number of kinds of inputs that halt, and it may be more.
    /// <summary>Follows every way through the program that ends soon enough, also those whose conditions no input meets.</summary>
    /// <param name="inputCount">The number of inputs.</param>
    /// <param name="stepLimit">The number of steps after which a way is given up.</param>
    /// <returns>The ways. A test of a number that does not depend on the inputs does not split a way.</returns>
    public IReadOnlyList<HaltingPath> HaltingPaths(int inputCount, int stepLimit)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(inputCount);
        var paths = new List<HaltingPath>();
        Follow(
            Start<FormalSum<Monomial, Rational>, Polynomials>(
                [.. Enumerable.Range(0, inputCount).Select(input => PolynomialTerms.Of(Monomial.Variable(input)))]),
            [],
            0,
            stepLimit);
        return paths;

        void Follow(
            FormalSum<Monomial, Rational>[] registers, (FormalSum<Monomial, Rational> Tested, bool IsNegative)[] conditions, int at, int left)
        {
            for (; left > 0; left--)
            {
                switch (_program[at])
                {
                    case RingInstruction.Halt halt:
                        paths.Add(new HaltingPath(conditions, registers[halt.Register]));
                        return;
                    case RingInstruction.JumpIfNegative jump when PolynomialValues<Rational, Rational>.IsConstant(registers[jump.Register], out var value):
                        at = value.Sign < 0 ? jump.Destination : at + 1;
                        break;
                    case RingInstruction.JumpIfNegative jump:
                        var tested = registers[jump.Register];
                        Follow([.. registers], [.. conditions, (tested, true)], jump.Destination, left - 1);
                        Follow([.. registers], [.. conditions, (tested, false)], at + 1, left - 1);
                        return;
                    default:
                        at = CarryOut<FormalSum<Monomial, Rational>, Polynomials>(
                            at, registers, value => PolynomialTerms.Sum((value, Monomial.Identity)));
                        break;
                }
            }
        }
    }

    private T[] Start<T, TRing>(IReadOnlyList<T> inputs)
        where TRing : struct, ICommutativeRing<T>
    {
        ArgumentNullException.ThrowIfNull(inputs);
        return inputs.Count <= _registerCount
            ? [.. inputs, .. Enumerable.Repeat(TRing.Identity, _registerCount - inputs.Count)]
            : throw new ArgumentException("Every input needs a register.", nameof(inputs));
    }

    // Carries out an instruction that neither tests nor stops, and says where to go on.
    private int CarryOut<T, TRing>(int at, T[] registers, Func<Rational, T> constant)
        where TRing : struct, ICommutativeRing<T>
    {
        switch (_program[at])
        {
            case RingInstruction.Load load:
                registers[load.Target] = constant(load.Value);
                break;
            case RingInstruction.Add add:
                registers[add.Target] = TRing.Combine(registers[add.Left], registers[add.Right]);
                break;
            case RingInstruction.Subtract subtract:
                registers[subtract.Target] = TRing.Combine(registers[subtract.Left], TRing.Invert(registers[subtract.Right]));
                break;
            case RingInstruction.Multiply multiply:
                registers[multiply.Target] = TRing.Multiply(registers[multiply.Left], registers[multiply.Right]);
                break;
            case RingInstruction.Jump jump:
                return jump.Destination;
            default:
                throw new InvalidOperationException("The machine does not know this instruction.");
        }

        return at + 1;
    }
}
