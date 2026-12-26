using System.Reflection;
using System.Reflection.Emit;

namespace DSAExperimentation.Benchmarks;

// The methods and types one method body names, read from its IL: every call, constructor,
// delegate target, field owner and type token. This is what lets a benchmark be categorised by
// the library code its arms actually reach rather than by a tag someone has to remember to write -
// the IL is the only place that relationship is recorded once the source is compiled.
internal static class MethodReferences
{
    private const int TwoByteOpCodePrefix = 0xFE;
    private const int OpCodeTableSize = 0x100;
    private const int TokenSize = sizeof(int);

    private static readonly OpCode[] OneByteOpCodes = new OpCode[OpCodeTableSize];
    private static readonly OpCode[] TwoByteOpCodes = new OpCode[OpCodeTableSize];

    static MethodReferences()
    {
        foreach (var field in typeof(OpCodes).GetFields(BindingFlags.Public | BindingFlags.Static))
        {
            if (field.GetValue(null) is OpCode opCode)
            {
                var value = (ushort)opCode.Value;

                if (value < OpCodeTableSize)
                {
                    OneByteOpCodes[value] = opCode;
                }
                else
                {
                    TwoByteOpCodes[value & (OpCodeTableSize - 1)] = opCode;
                }
            }
        }
    }

    // A method with no body - abstract, extern, an interface member - names nothing itself.
    //
    // A misread operand does not announce itself: the reader carries on from the wrong byte, and
    // small operands decode as harmless one-byte instructions until it happens to fall back into
    // step. So the read is strict instead - an undefined opcode, or a last instruction that does
    // not end exactly where the body does, throws rather than returning references read from the
    // wrong bytes.
    public static MethodBodyReferences Of(MethodBase method) => Collected(Instructions(method));

    // What is named to set a static field up, which its class does for all of them in one body. It is what stands between the
    // store before and the store into this field, for a field whose value is written where it is declared.
    public static MethodBodyReferences OfTheValueOf(FieldInfo field)
    {
        var value = new List<Instruction>();

        foreach (var instruction in field.DeclaringType?.TypeInitializer is { } initializer ? Instructions(initializer) : [])
        {
            value.Add(instruction);

            if (instruction.OpCode == OpCodes.Stsfld && instruction.Named?.DeclaringType == field.DeclaringType)
            {
                if (instruction.Named!.MetadataToken == field.MetadataToken)
                {
                    return Collected(value);
                }

                value.Clear();
            }
        }

        return Collected([]);
    }

    private static MethodBodyReferences Collected(IEnumerable<Instruction> instructions)
    {
        var body = new MethodBodyReferences([], [], [], [], GoesBack: false);

        foreach (var instruction in instructions)
        {
            body = body with { GoesBack = body.GoesBack || instruction.GoesBack };

            switch (instruction.Named)
            {
                case MethodBase target:
                    body.Methods.Add(target);
                    break;
                case Type type when instruction.OpCode == OpCodes.Ldtoken:
                    body.AskedAbout.Add(type);
                    break;
                case Type type:
                    body.Types.Add(type);
                    break;
                case FieldInfo { DeclaringType: { } owner } field:
                    body.Types.Add(owner);
                    body.Fields.Add(field);
                    break;
            }
        }

        return body;
    }

    private static List<Instruction> Instructions(MethodBase method)
    {
        var il = method.GetMethodBody()?.GetILAsByteArray() ?? [];
        var instructions = new List<Instruction>();
        var offset = 0;

        while (offset < il.Length)
        {
            var opCode = ReadOpCode(il, ref offset)
                ?? throw new InvalidOperationException($"{method.DeclaringType?.Name}.{method.Name}: no opcode at IL offset {offset - 1}.");
            var namesAMember = opCode.OperandType is OperandType.InlineMethod or OperandType.InlineTok or OperandType.InlineType
                or OperandType.InlineField;
            instructions.Add(new(
                opCode,
                namesAMember ? Resolve(method, BitConverter.ToInt32(il, offset)) : null,
                IsBranchBack(opCode.OperandType, il, offset)));
            offset += OperandSize(opCode.OperandType, il, offset);
        }

        return offset == il.Length
            ? instructions
            : throw new InvalidOperationException($"{method.DeclaringType?.Name}.{method.Name}: the last instruction overran the body.");
    }

    // Null for a byte no opcode is defined at, which the default OpCode marks with a size of zero.
    private static OpCode? ReadOpCode(byte[] il, ref int offset)
    {
        var first = il[offset++];
        var opCode = first == TwoByteOpCodePrefix ? TwoByteOpCodes[il[offset++]] : OneByteOpCodes[first];

        return opCode.Size == 0 ? null : opCode;
    }

    // A branch is measured from the instruction after it, so one that goes back lands before its own opcode.
    private static bool IsBranchBack(OperandType operandType, byte[] il, int offset) => operandType switch
    {
        OperandType.ShortInlineBrTarget => (sbyte)il[offset] < 0,
        OperandType.InlineBrTarget => BitConverter.ToInt32(il, offset) < 0,
        _ => false,
    };

    private static int OperandSize(OperandType operandType, byte[] il, int offset) => operandType switch
    {
        OperandType.InlineNone => 0,
        OperandType.ShortInlineBrTarget or OperandType.ShortInlineI or OperandType.ShortInlineVar => sizeof(byte),
        OperandType.InlineVar => sizeof(short),
        OperandType.InlineI8 or OperandType.InlineR => sizeof(long),
        OperandType.InlineSwitch => TokenSize + (BitConverter.ToInt32(il, offset) * TokenSize),
        _ => TokenSize,
    };

    // A token is resolved in the generic context of the method that holds it, and a token that
    // cannot be resolved there - a vararg call site, a member of an assembly that failed to load, a
    // generic method whose constraints that context does not meet (StateGraph<string>.NodesOf, reached
    // from Sliding Puzzle's catalog arm) - contributes nothing rather than failing the whole
    // categorisation.
    private static MemberInfo? Resolve(MethodBase method, int token)
    {
        var typeArguments = method.DeclaringType is { IsGenericType: true } owner ? owner.GetGenericArguments() : null;
        var methodArguments = method.IsGenericMethod ? method.GetGenericArguments() : null;

        try
        {
            return method.Module.ResolveMember(token, typeArguments, methodArguments);
        }
        catch (Exception exception) when (exception is ArgumentException or BadImageFormatException or TypeLoadException
            or MemberAccessException or IOException or System.Security.VerificationException)
        {
            // An unresolvable token names nothing this categorisation can use.
            return null;
        }
    }

    private readonly record struct Instruction(OpCode OpCode, MemberInfo? Named, bool GoesBack);
}

// What one method body names: the methods it calls, constructs or takes a delegate to, the types it
// uses directly, apart from them the types it only asks about, as typeof does, and the fields it reads
// or writes, whose owners are among the types. It goes back when one of its branches does, which is
// what a loop compiles to.
internal readonly record struct MethodBodyReferences(
    List<MethodBase> Methods, List<Type> Types, List<Type> AskedAbout, List<FieldInfo> Fields, bool GoesBack);
