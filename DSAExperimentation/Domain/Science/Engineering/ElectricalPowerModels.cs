namespace DSAExperimentation.Domain.Science.Engineering;

/// <summary>Finite electrical power-flow and RF link relations.</summary>
public static class ElectricalPowerModels
{
    /// <summary>The lossless two-bus power transfer P = (V1 V2 / X) sin δ.</summary>
    /// <param name="sendingVoltage">The sending-end voltage magnitude.</param>
    /// <param name="receivingVoltage">The receiving-end voltage magnitude.</param>
    /// <param name="reactance">The positive line reactance.</param>
    /// <param name="angleRadians">The voltage angle difference.</param>
    /// <returns>The transferable real power.</returns>
    public static double PowerTransfer(
        double sendingVoltage, double receivingVoltage, double reactance, double angleRadians)
    {
        if (reactance <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(reactance));
        }

        return sendingVoltage * receivingVoltage / reactance * Math.Sin(angleRadians);
    }

    /// <summary>The Friis free-space path loss in decibels.</summary>
    /// <param name="distanceMeters">The link distance, positive.</param>
    /// <param name="frequencyHz">The carrier frequency, positive.</param>
    /// <param name="lightSpeed">The speed of light.</param>
    /// <returns>The path loss in dB.</returns>
    public static double FreeSpacePathLossDb(
        double distanceMeters, double frequencyHz, double lightSpeed = 299_792_458.0)
    {
        if (distanceMeters <= 0 || frequencyHz <= 0 || lightSpeed <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(distanceMeters));
        }

        return 20 * Math.Log10((4 * Math.PI * distanceMeters * frequencyHz) / lightSpeed);
    }
}
