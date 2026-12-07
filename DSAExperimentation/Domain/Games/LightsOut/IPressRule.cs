namespace DSAExperimentation.Domain.Games.LightsOut;

// What pressing a button does in a Lights Out game: it advances some lights by one state each, a
// light listed twice by two. Lights and buttons are numbered from 0, and their counts need not agree.
// Classic Lights Out presses a cell and its edge neighbors on a grid (GridPresses); Merlin's magic
// square presses a corner's quadrant, an edge's side or the center's cross, patterns no neighborhood
// gives (MerlinsMagicSquare). Every press commutes with every other and pressing a button as many
// times as there are states does nothing, so a solution is a count of presses per button, and solving
// a board is a linear system over the states (LightsOutSystem).
/// <summary>The lights each button of a Lights Out game advances.</summary>
public interface IPressRule
{
    /// <summary>How many lights the board has.</summary>
    int LightCount { get; }

    /// <summary>How many buttons the board has.</summary>
    int ButtonCount { get; }

    /// <summary>Adds the lights one press of a button advances to a list, a light once for each state it advances.</summary>
    /// <param name="button">The button, from 0 below <see cref="ButtonCount"/>.</param>
    /// <param name="lights">The list the lights are added to; what it already holds stays.</param>
    void AddLightsAdvancedBy(int button, List<int> lights);
}
