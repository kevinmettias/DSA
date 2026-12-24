namespace DSAExperimentation.Domain.Mathematics.Relation;

/// <summary>What is asked of the relation between the worlds of a frame.</summary>
[Flags]
public enum FrameProperties
{
    /// <summary>Nothing: the logic K.</summary>
    None = 0,

    /// <summary>Every world reaches one: D.</summary>
    Serial = 1,

    /// <summary>Every world reaches itself: T.</summary>
    Reflexive = 2,

    /// <summary>What a world reaches in two steps it reaches in one: K4, and S4 together with reflexive.</summary>
    Transitive = 4,

    /// <summary>No path goes on for ever. Only together with transitive, which is the provability logic GL.</summary>
    WellFounded = 8,
}

// A world is described by formulas that must hold there and formulas that must fail. The description is broken up until only
// atoms and boxes are left. A box □A that must fail needs a world where A fails, and all that the necessary formulas say holds
// there too. If one of the descriptions contradicts itself on every way to break it up, the formula cannot fail, and the steps
// read backwards are its proof. On transitive frames a description can come back. The search then leads back to the world that
// had it, so it ends, because only finitely many sets of subformulas exist.
/// <summary>Decides modal logics, with a finite model against each formula that is no theorem.</summary>
public static class ModalDecision
{
    /// <summary>Decides whether a formula holds at every world of every frame of a kind.</summary>
    /// <param name="formula">The formula.</param>
    /// <param name="frames">The kind of frames.</param>
    /// <returns>True when it is a theorem of the logic of these frames.</returns>
    public static bool IsTheorem(ModalFormula formula, FrameProperties frames) => Countermodel(formula, frames) is null;

    /// <summary>Finds a finite model whose world 0 does not satisfy a formula.</summary>
    /// <param name="formula">The formula.</param>
    /// <param name="frames">The properties that the model's frame must have.</param>
    /// <returns>The model, or null when the formula is a theorem.</returns>
    /// <exception cref="ArgumentException">The properties exclude each other, or a well-founded frame is not to be transitive.</exception>
    public static KripkeModel? Countermodel(ModalFormula formula, FrameProperties frames)
    {
        ArgumentNullException.ThrowIfNull(formula);

        if (frames.HasFlag(FrameProperties.WellFounded) && frames != (FrameProperties.WellFounded | FrameProperties.Transitive))
        {
            throw new ArgumentException("A well-founded frame is only supported as a transitive one, and is neither serial nor reflexive.", nameof(frames));
        }

        return Refute(new Description([], formula), [], frames) is { } start ? ModelFrom(start, frames) : null;
    }

    private static World? Refute(Description description, List<(Description Description, World World)> path, FrameProperties frames)
    {
        foreach (var (earlier, known) in path)
        {
            if (Equals(earlier.Failing, description.Failing) && earlier.Holding.SetEquals(description.Holding))
            {
                return known;
            }
        }

        var world = new World();
        var pending = new Stack<(ModalFormula, bool)>(description.Holding.Select(holding => (holding, true)));

        if (description.Failing is { } failing)
        {
            pending.Push((failing, false));
        }

        return CanBe(world, pending, [], [], [.. path, (description, world)], frames) ? world : null;
    }

    private static bool CanBe(
        World world,
        Stack<(ModalFormula Formula, bool Holds)> pending,
        HashSet<ModalFormula> holding,
        HashSet<ModalFormula> failing,
        List<(Description, World)> path,
        FrameProperties frames)
    {
        while (pending.TryPop(out var next))
        {
            switch (next.Formula)
            {
                case ModalTrue when next.Holds:
                    break;
                case ModalTrue:
                    return false;
                case ModalNot negation:
                    pending.Push((negation.Inner, !next.Holds));
                    break;
                case ModalAnd conjunction when next.Holds:
                    pending.Push((conjunction.Left, true));
                    pending.Push((conjunction.Right, true));
                    break;
                case ModalAnd conjunction:
                    return CanFail(conjunction.Left) || CanFail(conjunction.Right);
                default:
                    if ((next.Holds ? failing : holding).Contains(next.Formula))
                    {
                        return false;
                    }

                    if ((next.Holds ? holding : failing).Add(next.Formula) && next is { Holds: true, Formula: ModalBox necessary }
                        && frames.HasFlag(FrameProperties.Reflexive))
                    {
                        pending.Push((necessary.Inner, true));
                    }

                    break;
            }
        }

        return HasSuccessors(world, holding, [.. failing.OfType<ModalBox>()], path, frames);

        bool CanFail(ModalFormula part) =>
            CanBe(world, new Stack<(ModalFormula, bool)>(pending.Reverse().Append((part, false))), [.. holding], [.. failing], path, frames);
    }

    private static bool HasSuccessors(
        World world, HashSet<ModalFormula> holding, List<ModalBox?> failing, List<(Description, World)> path, FrameProperties frames)
    {
        ModalBox[] necessary = [.. holding.OfType<ModalBox>()];
        var successors = new List<World>();

        // A serial frame needs a successor even if no box asks for one. Without necessary formulas any will do.
        if (frames.HasFlag(FrameProperties.Serial) && failing.Count == 0)
        {
            if (necessary.Length == 0)
            {
                successors.Add(world);
            }
            else
            {
                failing.Add(null);
            }
        }

        foreach (var box in failing)
        {
            HashSet<ModalFormula> carried = [.. necessary.Select(known => known.Inner)];

            if (frames.HasFlag(FrameProperties.Transitive))
            {
                carried.UnionWith(necessary);
            }

            // Where paths end there is a last world at which A fails, and □A holds there. This is Löb's rule.
            if (frames.HasFlag(FrameProperties.WellFounded) && box is not null)
            {
                carried.Add(box);
            }

            if (Refute(new Description(carried, box?.Inner), path, frames) is not { } successor)
            {
                return false;
            }

            successors.Add(successor);
        }

        (world.Atoms, world.Successors) = ([.. holding.OfType<ModalAtom>().Select(atom => atom.Name)], successors);
        return true;
    }

    private static KripkeModel ModelFrom(World start, FrameProperties frames)
    {
        var worlds = new List<World> { start };

        for (var index = 0; index < worlds.Count; index++)
        {
            worlds.AddRange(worlds[index].Successors.Distinct().Where(successor => !worlds.Contains(successor)).ToArray());
        }

        int[][] accessibility = [.. worlds.Select(world => Reached(world).Order().ToArray())];
        return new KripkeModel(accessibility, (state, atom) => worlds[state].Atoms.Contains(atom));

        int IndexOf(World world) => worlds.IndexOf(world);

        IEnumerable<int> Reached(World world)
        {
            var reached = world.Successors.Select(IndexOf).ToHashSet();

            if (frames.HasFlag(FrameProperties.Transitive))
            {
                var pending = new Queue<int>(reached);

                while (pending.TryDequeue(out var next))
                {
                    foreach (var further in worlds[next].Successors.Select(IndexOf).Where(reached.Add))
                    {
                        pending.Enqueue(further);
                    }
                }
            }

            return frames.HasFlag(FrameProperties.Reflexive) ? reached.Append(IndexOf(world)).Distinct() : reached;
        }
    }

    private sealed record Description(HashSet<ModalFormula> Holding, ModalFormula? Failing);

    private sealed class World
    {
        public HashSet<string> Atoms { get; set; } = [];

        public List<World> Successors { get; set; } = [];
    }
}
