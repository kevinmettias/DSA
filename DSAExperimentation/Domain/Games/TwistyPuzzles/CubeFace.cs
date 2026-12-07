namespace DSAExperimentation.Domain.Games.TwistyPuzzles;

// A cube's six faces, named as cubers name them: right and left across the x axis, up and down along
// y, front and back along z, each the outward direction of its stickers.
/// <summary>A face of a cube, by the cubers' names.</summary>
public enum CubeFace
{
    /// <summary>R: the face toward +x.</summary>
    Right = 0,

    /// <summary>L: the face toward -x.</summary>
    Left = 1,

    /// <summary>U: the face toward +y.</summary>
    Up = 2,

    /// <summary>D: the face toward -y.</summary>
    Down = 3,

    /// <summary>F: the face toward +z.</summary>
    Front = 4,

    /// <summary>B: the face toward -z.</summary>
    Back = 5,
}
