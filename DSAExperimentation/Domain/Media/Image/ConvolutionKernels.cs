namespace DSAExperimentation.Domain.Media.Image;

/// <summary>Two-dimensional convolution and the standard image kernels over it.</summary>
public static class ConvolutionKernels
{
    /// <summary>The three-by-three Sobel horizontal-derivative stencil, for <see cref="Correlate"/>.</summary>
    public static double[,] SobelX => new double[,]
    {
        { -1.0, 0.0, 1.0 },
        { -2.0, 0.0, 2.0 },
        { -1.0, 0.0, 1.0 },
    };

    /// <summary>The three-by-three Sobel vertical-derivative stencil, for <see cref="Correlate"/>.</summary>
    public static double[,] SobelY => new double[,]
    {
        { -1.0, -2.0, -1.0 },
        { 0.0, 0.0, 0.0 },
        { 1.0, 2.0, 1.0 },
    };

    /// <summary>The three-by-three Laplacian kernel: neighbours plus, centre minus four.</summary>
    public static double[,] LaplacianKernel => new double[,]
    {
        { 0.0, 1.0, 0.0 },
        { 1.0, -4.0, 1.0 },
        { 0.0, 1.0, 0.0 },
    };

    /// <summary>Convolves an image with a kernel, treating out-of-range cells as zero.</summary>
    /// <param name="image">The source image, indexed [row, column].</param>
    /// <param name="kernel">The odd-sized kernel, indexed [row, column] and centred.</param>
    /// <returns>The convolved image of the same size, in which each cell has spread out as a copy of the kernel.</returns>
    public static double[,] Convolve(double[,] image, double[,] kernel)
    {
        ArgumentNullException.ThrowIfNull(kernel);
        var (rows, columns) = (kernel.GetLength(0), kernel.GetLength(1));
        var turned = new double[rows, columns];

        for (var row = 0; row < rows; row++)
        {
            for (var column = 0; column < columns; column++)
            {
                turned[row, column] = kernel[rows - 1 - row, columns - 1 - column];
            }
        }

        return Correlate(image, turned);
    }

    /// <summary>
    /// Correlates an image with a stencil, treating out-of-range cells as zero. This is convolution with the stencil
    /// turned by half a turn, and the two agree for a stencil with that symmetry.
    /// </summary>
    /// <param name="image">The source image, indexed [row, column].</param>
    /// <param name="kernel">The odd-sized stencil of weights, indexed [row, column] and centred.</param>
    /// <returns>The image of the same size in which each cell is the weighted sum of its neighbourhood.</returns>
    public static double[,] Correlate(double[,] image, double[,] kernel)
    {
        ArgumentNullException.ThrowIfNull(image);
        ArgumentNullException.ThrowIfNull(kernel);
        var kernelRows = kernel.GetLength(0);
        var kernelColumns = kernel.GetLength(1);
        if (kernelRows % 2 == 0 || kernelColumns % 2 == 0)
        {
            throw new ArgumentException("A centred kernel needs odd dimensions.", nameof(kernel));
        }

        var centreRow = kernelRows / 2;
        var centreColumn = kernelColumns / 2;
        var result = new double[image.GetLength(0), image.GetLength(1)];

        for (var row = 0; row < image.GetLength(0); row++)
        {
            for (var column = 0; column < image.GetLength(1); column++)
            {
                var sum = 0.0;

                for (var kernelRow = 0; kernelRow < kernelRows; kernelRow++)
                {
                    for (var kernelColumn = 0; kernelColumn < kernelColumns; kernelColumn++)
                    {
                        var sourceRow = row + kernelRow - centreRow;
                        var sourceColumn = column + kernelColumn - centreColumn;

                        if (sourceRow >= 0 && sourceRow < image.GetLength(0)
                            && sourceColumn >= 0 && sourceColumn < image.GetLength(1))
                        {
                            sum += image[sourceRow, sourceColumn] * kernel[kernelRow, kernelColumn];
                        }
                    }
                }

                result[row, column] = sum;
            }
        }

        return result;
    }

    /// <summary>Builds a normalized odd-sized Gaussian kernel with the given standard deviation.</summary>
    /// <param name="sigma">The positive standard deviation in cells.</param>
    /// <returns>The normalized kernel.</returns>
    public static double[,] GaussianKernel(double sigma)
    {
        if (sigma <= 0.0)
        {
            throw new ArgumentOutOfRangeException(nameof(sigma), sigma, "Sigma must be positive.");
        }

        var radius = Math.Max(1, (int)Math.Ceiling(3.0 * sigma));
        var size = (radius * 2) + 1;
        var kernel = new double[size, size];
        var total = 0.0;
        var denominator = 2.0 * sigma * sigma;

        for (var row = 0; row < size; row++)
        {
            for (var column = 0; column < size; column++)
            {
                var dy = row - radius;
                var dx = column - radius;
                var value = Math.Exp(-((dx * dx) + (dy * dy)) / denominator);
                kernel[row, column] = value;
                total += value;
            }
        }

        for (var row = 0; row < size; row++)
        {
            for (var column = 0; column < size; column++)
            {
                kernel[row, column] /= total;
            }
        }

        return kernel;
    }

    /// <summary>Blurs an image with a normalized Gaussian kernel.</summary>
    /// <param name="image">The source image.</param>
    /// <param name="sigma">The positive standard deviation in cells.</param>
    /// <returns>The blurred image.</returns>
    public static double[,] GaussianBlur(double[,] image, double sigma) =>
        Convolve(image, GaussianKernel(sigma));

    /// <summary>Computes the horizontal Sobel derivative of an image.</summary>
    /// <param name="image">The source image.</param>
    /// <returns>The horizontal gradient image.</returns>
    public static double[,] SobelHorizontal(double[,] image) => Correlate(image, SobelX);

    /// <summary>Computes the vertical Sobel derivative of an image.</summary>
    /// <param name="image">The source image.</param>
    /// <returns>The vertical gradient image.</returns>
    public static double[,] SobelVertical(double[,] image) => Correlate(image, SobelY);

    /// <summary>Computes the discrete Laplacian of an image.</summary>
    /// <param name="image">The source image.</param>
    /// <returns>The Laplacian image.</returns>
    public static double[,] Laplacian(double[,] image) => Convolve(image, LaplacianKernel);
}
