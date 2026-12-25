namespace DSAExperimentation.Transitions.Scheduling;

// When to look at something again (spaced repetition): what is remembered about an item is a small
// value, each answer turns it into the next one, and the value says how many days to wait. The rule
// knows neither the items nor the calendar; ReviewQueue has those.
/// <summary>Decides how long to wait before an item is reviewed again, from the answers given so far.</summary>
/// <typeparam name="TMemory">What the rule keeps about one item between reviews.</typeparam>
/// <typeparam name="TGrade">How an answer is judged.</typeparam>
public interface IReviewRule<TMemory, in TGrade>
{
    /// <summary>What is known of an item before its first review.</summary>
    TMemory Fresh { get; }

    /// <summary>Takes an answer into account.</summary>
    /// <param name="memory">What was known of the item before the answer.</param>
    /// <param name="grade">How good the answer was.</param>
    /// <returns>What is known of the item now.</returns>
    TMemory After(TMemory memory, TGrade grade);

    /// <summary>The number of days from the last review to the next, at least 1 once there was an answer.</summary>
    /// <param name="memory">What is known of the item.</param>
    /// <returns>The days to wait.</returns>
    int IntervalOf(TMemory memory);

    /// <summary>Says whether an answer was so weak that the item is asked again on the same day.</summary>
    /// <param name="grade">How good the answer was.</param>
    /// <returns><c>true</c> when the item is asked again before the day ends.</returns>
    bool AsksAgain(TGrade grade);
}
