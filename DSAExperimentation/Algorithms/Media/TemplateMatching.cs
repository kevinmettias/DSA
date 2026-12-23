namespace DSAExperimentation.Algorithms.Media;

/// <summary>Template matching by sliding-window sum of squared differences.</summary>
public static class TemplateMatching
{
    /// <summary>Finds the top-left image position of the template with the smallest squared-difference sum.</summary>
    /// <param name="image">The source image [row, column].</param>
    /// <param name="template">The template image, smaller than or equal to the source.</param>
    /// <returns>The best top-left row, column and its squared-difference score.</returns>
    public static (int Row, int Column, double Score) FindBest(double[,] image, double[,] template)
    {
        ArgumentNullException.ThrowIfNull(image);
        ArgumentNullException.ThrowIfNull(template);
        var templateRows = template.GetLength(0);
        var templateColumns = template.GetLength(1);
        if (templateRows == 0 || templateColumns == 0
            || templateRows > image.GetLength(0) || templateColumns > image.GetLength(1))
        {
            throw new ArgumentException("The template must be nonempty and fit inside the image.", nameof(template));
        }

        var bestRow = 0;
        var bestColumn = 0;
        var bestScore = double.PositiveInfinity;

        for (var row = 0; row <= image.GetLength(0) - templateRows; row++)
        {
            for (var column = 0; column <= image.GetLength(1) - templateColumns; column++)
            {
                var score = 0.0;

                for (var templateRow = 0; templateRow < templateRows; templateRow++)
                {
                    for (var templateColumn = 0; templateColumn < templateColumns; templateColumn++)
                    {
                        var difference = image[row + templateRow, column + templateColumn]
                            - template[templateRow, templateColumn];
                        score += difference * difference;
                    }
                }

                if (score < bestScore)
                {
                    bestScore = score;
                    bestRow = row;
                    bestColumn = column;
                }
            }
        }

        return (bestRow, bestColumn, bestScore);
    }
}
