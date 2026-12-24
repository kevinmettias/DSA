namespace DSAExperimentation.Domain.Media.Image;

// Binary morphology over a finite rectangular image grid. Dilation is the join over the reflected structuring element
// (the Minkowski sum) and erosion the meet over the element itself. That makes the two adjoint, so that opening never
// adds a cell and closing never removes one.
/// <summary>Binary morphology: dilation, erosion, opening and closing.</summary>
public static class Morphology
{
    /// <summary>The three-by-three cross structuring element, the default neighbourhood.</summary>
    public static IReadOnlyList<(int Dx, int Dy)> Cross { get; } =
    [
        (0, 0), (1, 0), (-1, 0), (0, 1), (0, -1),
    ];

    /// <summary>The three-by-three full square structuring element.</summary>
    public static IReadOnlyList<(int Dx, int Dy)> Square { get; } =
    [
        (-1, -1), (0, -1), (1, -1),
        (-1, 0), (0, 0), (1, 0),
        (-1, 1), (0, 1), (1, 1),
    ];

    /// <summary>
    /// Dilates a binary image: the structuring element is stamped on every set cell, so a cell is set when stepping
    /// back from it by some offset reaches a set cell.
    /// </summary>
    /// <param name="image">The source image, indexed [row, column].</param>
    /// <param name="structuringElement">The relative neighbourhood offsets.</param>
    /// <returns>The dilated image of the same size.</returns>
    public static bool[,] Dilate(bool[,] image, IReadOnlyList<(int Dx, int Dy)>? structuringElement = null)
    {
        ArgumentNullException.ThrowIfNull(image);
        var neighbourhood = structuringElement ?? Cross;
        var result = new bool[image.GetLength(0), image.GetLength(1)];

        for (var row = 0; row < image.GetLength(0); row++)
        {
            for (var column = 0; column < image.GetLength(1); column++)
            {
                foreach (var (dx, dy) in neighbourhood)
                {
                    var sourceRow = row - dy;
                    var sourceColumn = column - dx;

                    if (sourceRow >= 0 && sourceRow < image.GetLength(0)
                        && sourceColumn >= 0 && sourceColumn < image.GetLength(1)
                        && image[sourceRow, sourceColumn])
                    {
                        result[row, column] = true;
                        break;
                    }
                }
            }
        }

        return result;
    }

    /// <summary>Erodes a binary image: a cell is set when every structuring-element neighbour inside the image is set.</summary>
    /// <param name="image">The source image, indexed [row, column].</param>
    /// <param name="structuringElement">The relative neighbourhood offsets.</param>
    /// <returns>The eroded image of the same size.</returns>
    public static bool[,] Erode(bool[,] image, IReadOnlyList<(int Dx, int Dy)>? structuringElement = null)
    {
        ArgumentNullException.ThrowIfNull(image);
        var neighbourhood = structuringElement ?? Cross;
        var result = new bool[image.GetLength(0), image.GetLength(1)];

        for (var row = 0; row < image.GetLength(0); row++)
        {
            for (var column = 0; column < image.GetLength(1); column++)
            {
                var inside = true;

                foreach (var (dx, dy) in neighbourhood)
                {
                    var sourceRow = row + dy;
                    var sourceColumn = column + dx;

                    if (sourceRow >= 0 && sourceRow < image.GetLength(0)
                        && sourceColumn >= 0 && sourceColumn < image.GetLength(1)
                        && !image[sourceRow, sourceColumn])
                    {
                        inside = false;
                        break;
                    }
                }

                result[row, column] = inside;
            }
        }

        return result;
    }

    /// <summary>Opens an image: erosion followed by dilation.</summary>
    /// <param name="image">The source image.</param>
    /// <param name="structuringElement">The relative neighbourhood offsets.</param>
    /// <returns>The opened image.</returns>
    public static bool[,] Open(bool[,] image, IReadOnlyList<(int Dx, int Dy)>? structuringElement = null) =>
        Dilate(Erode(image, structuringElement), structuringElement);

    /// <summary>Closes an image: dilation followed by erosion.</summary>
    /// <param name="image">The source image.</param>
    /// <param name="structuringElement">The relative neighbourhood offsets.</param>
    /// <returns>The closed image.</returns>
    public static bool[,] Close(bool[,] image, IReadOnlyList<(int Dx, int Dy)>? structuringElement = null) =>
        Erode(Dilate(image, structuringElement), structuringElement);
}
