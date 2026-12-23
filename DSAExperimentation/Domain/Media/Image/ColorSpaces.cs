namespace DSAExperimentation.Domain.Media.Image;

/// <summary>An RGB colour with channels normalized to [0, 1].</summary>
/// <param name="Red">The red channel.</param>
/// <param name="Green">The green channel.</param>
/// <param name="Blue">The blue channel.</param>
public readonly record struct Rgb(double Red, double Green, double Blue);

/// <summary>An HSV colour: hue in degrees [0, 360), saturation and value in [0, 1].</summary>
/// <param name="Hue">The hue in degrees.</param>
/// <param name="Saturation">The saturation.</param>
/// <param name="Value">The value (brightness).</param>
public readonly record struct Hsv(double Hue, double Saturation, double Value);

/// <summary>A CMYK colour with channels normalized to [0, 1].</summary>
/// <param name="Cyan">The cyan channel.</param>
/// <param name="Magenta">The magenta channel.</param>
/// <param name="Yellow">The yellow channel.</param>
/// <param name="Key">The black channel.</param>
public readonly record struct Cmyk(double Cyan, double Magenta, double Yellow, double Key);

/// <summary>A full-range BT.601 YCbCr colour with channels normalized to [0, 1].</summary>
/// <param name="Luma">The luma Y.</param>
/// <param name="BlueDifference">The blue-difference chroma Cb.</param>
/// <param name="RedDifference">The red-difference chroma Cr.</param>
public readonly record struct YCbCr(double Luma, double BlueDifference, double RedDifference);

/// <summary>Conversions between the RGB, HSV, CMYK and BT.601 YCbCr colour coordinates.</summary>
public static class ColorSpaces
{
    private const double FullTurn = 360.0;
    private const double Sector = 60.0;
    private const double SectorCount = 6.0;
    private const double Half = 0.5;

    /// <summary>Converts an RGB colour to HSV.</summary>
    /// <param name="rgb">The RGB colour.</param>
    /// <returns>The HSV colour.</returns>
    public static Hsv RgbToHsv(Rgb rgb)
    {
        var max = Math.Max(rgb.Red, Math.Max(rgb.Green, rgb.Blue));
        var min = Math.Min(rgb.Red, Math.Min(rgb.Green, rgb.Blue));
        var delta = max - min;
        var hue = 0.0;

        if (delta > 0.0)
        {
            hue = Sector * HueSector(rgb, max, delta);
            hue = ((hue % FullTurn) + FullTurn) % FullTurn;
        }

        var saturation = max == 0.0 ? 0.0 : delta / max;
        return new Hsv(hue, saturation, max);
    }

    /// <summary>Converts an HSV colour to RGB.</summary>
    /// <param name="hsv">The HSV colour.</param>
    /// <returns>The RGB colour.</returns>
    public static Rgb HsvToRgb(Hsv hsv)
    {
        var hue = ((hsv.Hue % FullTurn) + FullTurn) % FullTurn;
        var chroma = hsv.Value * hsv.Saturation;
        var sector = hue / Sector;
        var intermediate = chroma * (1.0 - Math.Abs((sector % 2.0) - 1.0));
        var (red, green, blue) = ((int)Math.Floor(sector)) switch
        {
            0 => (chroma, intermediate, 0.0),
            1 => (intermediate, chroma, 0.0),
            2 => (0.0, chroma, intermediate),
            3 => (0.0, intermediate, chroma),
            4 => (intermediate, 0.0, chroma),
            _ => (chroma, 0.0, intermediate),
        };

        var match = hsv.Value - chroma;
        return new Rgb(red + match, green + match, blue + match);
    }

    /// <summary>Converts an RGB colour to CMYK.</summary>
    /// <param name="rgb">The RGB colour.</param>
    /// <returns>The CMYK colour.</returns>
    public static Cmyk RgbToCmyk(Rgb rgb)
    {
        var key = 1.0 - Math.Max(rgb.Red, Math.Max(rgb.Green, rgb.Blue));

        if (key >= 1.0)
        {
            return new Cmyk(0.0, 0.0, 0.0, 1.0);
        }

        var scale = 1.0 - key;
        return new Cmyk(
            (1.0 - rgb.Red - key) / scale,
            (1.0 - rgb.Green - key) / scale,
            (1.0 - rgb.Blue - key) / scale,
            key);
    }

    /// <summary>Converts a CMYK colour to RGB.</summary>
    /// <param name="cmyk">The CMYK colour.</param>
    /// <returns>The RGB colour.</returns>
    public static Rgb CmykToRgb(Cmyk cmyk)
    {
        var scale = 1.0 - cmyk.Key;
        return new Rgb(
            (1.0 - cmyk.Cyan) * scale,
            (1.0 - cmyk.Magenta) * scale,
            (1.0 - cmyk.Yellow) * scale);
    }

    /// <summary>Converts an RGB colour to full-range BT.601 YCbCr.</summary>
    /// <param name="rgb">The RGB colour.</param>
    /// <returns>The YCbCr colour.</returns>
    public static YCbCr RgbToYCbCr(Rgb rgb)
    {
        var luma = (0.299 * rgb.Red) + (0.587 * rgb.Green) + (0.114 * rgb.Blue);
        var blueDifference = Half + (-0.168736 * rgb.Red) + (-0.331264 * rgb.Green) + (Half * rgb.Blue);
        var redDifference = Half + (Half * rgb.Red) + (-0.418688 * rgb.Green) + (-0.081312 * rgb.Blue);
        return new YCbCr(luma, blueDifference, redDifference);
    }

    /// <summary>Converts a full-range BT.601 YCbCr colour to RGB.</summary>
    /// <param name="ycbcr">The YCbCr colour.</param>
    /// <returns>The RGB colour.</returns>
    public static Rgb YCbCrToRgb(YCbCr ycbcr)
    {
        var blueDifference = ycbcr.BlueDifference - Half;
        var redDifference = ycbcr.RedDifference - Half;

        return new Rgb(
            ycbcr.Luma + (1.402 * redDifference),
            ycbcr.Luma - (0.344136 * blueDifference) - (0.714136 * redDifference),
            ycbcr.Luma + (1.772 * blueDifference));
    }

    private static double HueSector(Rgb rgb, double max, double delta)
    {
        if (max == rgb.Red)
        {
            return (rgb.Green - rgb.Blue) / delta + (rgb.Green < rgb.Blue ? SectorCount : 0.0);
        }

        if (max == rgb.Green)
        {
            return (rgb.Blue - rgb.Red) / delta + 2.0;
        }

        return (rgb.Red - rgb.Green) / delta + 4.0;
    }
}
