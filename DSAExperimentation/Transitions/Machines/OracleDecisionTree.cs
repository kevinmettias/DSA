namespace DSAExperimentation.Transitions.Machines;

// What a program can do that may ask yes-or-no questions: which question comes first, what follows after each answer, and
// what comes out in the end. The oracle is whoever answers, and the program works the same whatever set the oracle stands
// for, which makes this the model of computing relative to a set, the one behind the Turing jump.
//
// Of finds the tree of a program that is there already, by running it: once for each way the answers can fall. So a general
// algorithm that asks its strategies about their data is a tree as soon as somebody else answers for them, and can be
// written out, measured or compared. A comparison sort of n values is a tree with n! leaves or more, which is why it takes
// log n! questions; a fold over a node with two places asks whether each is taken.
/// <summary>A program that asks yes-or-no questions, as the tree of its questions.</summary>
/// <typeparam name="TQuestion">What is asked. Equal questions have one answer.</typeparam>
/// <typeparam name="TResult">What comes out.</typeparam>
public abstract record OracleDecisionTree<TQuestion, TResult>
{
    private OracleDecisionTree()
    {
    }

    /// <summary>The most questions asked on one way down.</summary>
    public int Depth => Fold(_ => 0, (_, whenFalse, whenTrue) => 1 + Math.Max(whenFalse, whenTrue));

    /// <summary>The number of ways the questions can be answered.</summary>
    public int Outcomes => Fold(_ => 1, (_, whenFalse, whenTrue) => whenFalse + whenTrue);

    /// <summary>The tree of a program, found by running the program once for each of its outcomes.</summary>
    /// <param name="program">
    /// The program, which puts its questions to the oracle it is handed. It must do the same each time it is given the same
    /// answers, and must come to an end whatever they are.
    /// </param>
    /// <returns>The tree. A question that was answered already is not asked again.</returns>
    public static OracleDecisionTree<TQuestion, TResult> Of(Func<Predicate<TQuestion>, TResult> program)
    {
        ArgumentNullException.ThrowIfNull(program);
        return After(program, []);
    }

    /// <summary>Runs the program that the tree stands for.</summary>
    /// <param name="oracle">Answers the questions.</param>
    /// <returns>What comes out.</returns>
    public TResult Decide(Predicate<TQuestion> oracle)
    {
        ArgumentNullException.ThrowIfNull(oracle);
        var place = this;

        while (place is Query query)
        {
            place = oracle(query.Question) ? query.WhenTrue : query.WhenFalse;
        }

        return ((Leaf)place).Value;
    }

    /// <summary>Works something out from the leaves up.</summary>
    /// <typeparam name="TOutcome">What is worked out.</typeparam>
    /// <param name="leaf">What it is for a result.</param>
    /// <param name="query">What it is for a question, from what it is after "no" and after "yes".</param>
    /// <returns>What it is for the whole tree.</returns>
    public TOutcome Fold<TOutcome>(Func<TResult, TOutcome> leaf, Func<TQuestion, TOutcome, TOutcome, TOutcome> query)
    {
        ArgumentNullException.ThrowIfNull(leaf);
        ArgumentNullException.ThrowIfNull(query);
        return this is Query asked
            ? query(asked.Question, asked.WhenFalse.Fold(leaf, query), asked.WhenTrue.Fold(leaf, query))
            : leaf(((Leaf)this).Value);
    }

    // One run answers "no" to everything that is new to it, and so goes down the leftmost way below the answers given. Each
    // question met on that way has another side, which is the same problem with one more answer given.
    private static OracleDecisionTree<TQuestion, TResult> After(
        Func<Predicate<TQuestion>, TResult> program, IReadOnlyList<(TQuestion Question, bool Answer)> given)
    {
        var way = given.ToList();
        OracleDecisionTree<TQuestion, TResult> tree = new Leaf(program(Answer));

        for (var last = way.Count - 1; last >= given.Count; last--)
        {
            var question = way[last].Question;
            tree = new Query(question, tree, After(program, [.. way.Take(last), (question, true)]));
        }

        return tree;

        bool Answer(TQuestion question)
        {
            foreach (var (asked, answer) in way)
            {
                if (EqualityComparer<TQuestion>.Default.Equals(asked, question))
                {
                    return answer;
                }
            }

            way.Add((question, false));
            return false;
        }
    }

    /// <summary>The end: nothing more is asked.</summary>
    /// <param name="Value">What comes out.</param>
    public sealed record Leaf(TResult Value) : OracleDecisionTree<TQuestion, TResult>;

    /// <summary>A question, and what follows each answer.</summary>
    /// <param name="Question">What is asked.</param>
    /// <param name="WhenFalse">What follows "no".</param>
    /// <param name="WhenTrue">What follows "yes".</param>
    public sealed record Query(
        TQuestion Question, OracleDecisionTree<TQuestion, TResult> WhenFalse, OracleDecisionTree<TQuestion, TResult> WhenTrue)
        : OracleDecisionTree<TQuestion, TResult>;
}
