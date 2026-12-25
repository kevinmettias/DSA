namespace DSAExperimentation.Transitions.Allocation.Arenas;

// The generation rules that never hand a slot's generation out twice (program S, R9): where a slot's generations are
// spent, the rule refuses - the slot is retired - rather than wrap. It adds a law and no member, as §21.14 names every
// stronger promise something relies on: PermanentHandleArena takes only such a rule, so a wrapping rule cannot be
// configured into an arena that promises permanent handles.
//
// Law: from First, the generations TryAdvance hands out for one slot strictly increase, so none repeats.
/// <summary>A generation rule that retires a spent slot rather than reuse one of its generations.</summary>
public interface IRetiringGenerationRule : IGenerationRule;
