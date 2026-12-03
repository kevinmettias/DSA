using System.Reflection;
using System.Text.Json.Nodes;

namespace DSAExperimentation.LeetCode.Harness;

// How one strategy of a design question answers LeetCode's call scripts (ARCHITECTURE 17.13): the strategy is
// a factory that takes the constructor's inputs and makes the instance the script calls, and each of the
// question's calls is bound to the method that answers it (CatalogCallBinder). A replay makes the instance,
// then each call in turn, reading each argument into the parameter that takes it. A replay may record every
// input it reads, with a name saying which constructor or call it belongs to, so a later reading of the same
// object shows what the strategy left.
internal sealed class CatalogCalls(MethodInfo factory, IReadOnlyDictionary<string, MethodInfo> answererByCall)
{
    // An argument LeetCode lists as null, as a missing tree child is written.
    private const string JsonNull = "null";

    // The names a recorded input is labelled with: the constructor's, and a call's with its index.
    private const string ConstructorLabel = "the constructor";
    private const string CallLabel = "call";
    private const string InputLabel = "input";

    private readonly MethodInfo _factory = factory;
    private readonly IReadOnlyDictionary<string, MethodInfo> _answererByCall = answererByCall;

    // The script's answer as LeetCode writes it: null for the constructor, then each call's return value,
    // or null for a call that returns nothing.
    public JsonArray AnswerTo(IReadOnlyList<string> calls, JsonArray arguments) => Replay(calls, arguments, watch: null);

    // The answer, with every input the replay read, in the order it read them, beside what each looked like
    // when it was read: the snapshot is taken then, so a later reading of the same object shows the change.
    public (JsonArray Answer, IReadOnlyList<(string Name, object? Value, CatalogInputSnapshot Before)> Inputs) AnswerToWithInputs(
        IReadOnlyList<string> calls, JsonArray arguments)
    {
        var inputs = new List<(string Name, object? Value, CatalogInputSnapshot Before)>();
        var answer = Replay(calls, arguments, new InputWatch(ConstructorLabel, inputs));

        return (answer, inputs);
    }

    // One argument of a call, from the array LeetCode lists the call's arguments in, as notation to read.
    public static string ArgumentTextOf(JsonNode? arguments, int position) =>
        arguments?.AsArray()[position]?.ToJsonString() ?? JsonNull;

    private JsonArray Replay(IReadOnlyList<string> calls, JsonArray arguments, InputWatch? watch)
    {
        var constructorArguments = ArgumentsOf(_factory.GetParameters(), arguments[0], watch);
        var target = Invoke(_factory, null, constructorArguments);
        var answers = new JsonArray { null };

        for (var call = 1; call < calls.Count; call++)
        {
            var forCall = watch is null ? null : new InputWatch($"{CallLabel} {call}", watch.Inputs);
            var answer = AnswerOf(_answererByCall[calls[call]], target, arguments[call], forCall);
            answers.Add(answer);
        }

        return answers;
    }

    private static JsonNode? AnswerOf(MethodInfo answerer, object? target, JsonNode? arguments, InputWatch? watch)
    {
        var returned = CallOf(answerer, target, arguments, watch);

        if (answerer.ReturnType == typeof(void))
        {
            return null;
        }

        return AnswerNotation.Of(returned);
    }

    // A Calls method takes the instance before the call's arguments; the instance's own method is called on it.
    private static object? CallOf(MethodInfo answerer, object? target, JsonNode? arguments, InputWatch? watch)
    {
        var parameters = answerer.GetParameters();

        if (!answerer.IsStatic)
        {
            var own = ArgumentsOf(parameters, arguments, watch);
            return Invoke(answerer, target, own);
        }

        object?[] withTarget = [target, .. ArgumentsOf(parameters[1..], arguments, watch)];
        return Invoke(answerer, null, withTarget);
    }

    private static object? Invoke(MethodInfo method, object? target, object?[] arguments) =>
        method.Invoke(target, BindingFlags.DoNotWrapExceptions, binder: null, arguments, culture: null);

    // A call's arguments, as LeetCode lists them, read into the parameters that take them; each is recorded
    // when the replay watches.
    private static object?[] ArgumentsOf(ParameterInfo[] parameters, JsonNode? arguments, InputWatch? watch)
    {
        var values = new object?[parameters.Length];

        for (var position = 0; position < parameters.Length; position++)
        {
            var text = ArgumentTextOf(arguments, position);
            var value = NotationReader.Read(text, parameters[position].ParameterType);
            values[position] = value;

            if (watch is not null)
            {
                watch.Inputs.Add(($"{watch.Owner} {InputLabel} {position}", value, CatalogInputSnapshot.Of(value)));
            }
        }

        return values;
    }

    // Where a replay hands each input it reads: the name of the constructor or call it belongs to, and the
    // list the inputs and their snapshots go in.
    private sealed record InputWatch(string Owner, List<(string Name, object? Value, CatalogInputSnapshot Before)> Inputs);
}
