using System.Reflection;
using System.Reflection.Emit;
using DSAExperimentation.Experiments.Declarations;

namespace DSAExperimentation.Benchmarks.Tests.Experiments;

// The types a benchmark arm constructs, read from its compiled body (phase 5, P5.1). A hand-written strategy-swap arm
// builds its configuration inline - `new X<...>(...)` handed to its readings - so each configuration and each of its
// components is a newobj instruction in the arm's IL; a generated arm (P5.3) calls its configuration's declared
// factory, whose return type is the configuration's; a prepared arm reads its configuration from the generated field
// the preparation method filled. Walking the instruction stream with the operand sizes System.Reflection.Emit's
// opcode table gives, and resolving each newobj's constructor, factory call and declared field token, names those types
// exactly, generic arguments and all, with no source parsing. The declaration test keeps the ones that state the
// family's contract.
internal static class ArmConstructions
{
    private const byte TwoByteOpCodePrefix = 0xFE;
    private const int SwitchTargetSize = 4;
    private const int BitsInAByte = 8;

    private static readonly Dictionary<short, OpCode> OpCodesByValue =
        typeof(OpCodes).GetFields(BindingFlags.Public | BindingFlags.Static)
            .Select(field => field.GetValue(null))
            .OfType<OpCode>()
            .ToDictionary(opCode => opCode.Value);

    // The declaring type of every constructor the method's body calls with newobj, and the return type of every declared
    // factory it calls, in instruction order.
    internal static List<Type> ConstructedTypes(MethodInfo method)
    {
        var il = method.GetMethodBody()?.GetILAsByteArray() ?? [];
        var types = new List<Type>();

        for (var offset = 0; offset < il.Length;)
        {
            var opCode = ReadOpCode(il, ref offset);

            if (opCode == OpCodes.Newobj && method.Module.ResolveMethod(BitConverter.ToInt32(il, offset)) is { DeclaringType: { } type })
            {
                types.Add(type);
            }

            if (opCode == OpCodes.Call && method.Module.ResolveMethod(BitConverter.ToInt32(il, offset)) is MethodInfo factory
                && factory.IsDefined(typeof(ConfigurationAttribute)))
            {
                types.Add(factory.ReturnType);
            }

            if (opCode == OpCodes.Ldfld && method.Module.ResolveField(BitConverter.ToInt32(il, offset)) is { } field
                && field.Name.StartsWith("_declared", StringComparison.Ordinal))
            {
                types.Add(field.FieldType);
            }

            offset += OperandSize(opCode, il, offset);
        }

        return types.Distinct().ToList();
    }

    private static OpCode ReadOpCode(byte[] il, ref int offset)
    {
        var first = il[offset++];

        if (first != TwoByteOpCodePrefix)
        {
            return OpCodesByValue[first];
        }

        return OpCodesByValue[unchecked((short)((first << BitsInAByte) | il[offset++]))];
    }

    private static int OperandSize(OpCode opCode, byte[] il, int offset) => opCode.OperandType switch
    {
        OperandType.InlineNone => 0,
        OperandType.ShortInlineBrTarget or OperandType.ShortInlineI or OperandType.ShortInlineVar => sizeof(byte),
        OperandType.InlineVar => sizeof(short),
        OperandType.InlineI8 or OperandType.InlineR => sizeof(long),
        OperandType.InlineSwitch => sizeof(int) + (BitConverter.ToInt32(il, offset) * SwitchTargetSize),
        _ => sizeof(int),
    };
}
