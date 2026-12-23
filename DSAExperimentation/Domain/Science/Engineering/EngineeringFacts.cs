using DSAExperimentation.Domain.Mathematics.Algebra.Rings;

namespace DSAExperimentation.Domain.Science.Engineering;

/// <summary>Mechanical and civil engineering relations: springs, beam reactions and torque.</summary>
public static class MechanicalEngineering
{
    /// <summary>Two springs in series have stiffness (1/k1 + 1/k2)^(-1).</summary>
    /// <param name="first">The first stiffness.</param>
    /// <param name="second">The second stiffness.</param>
    /// <returns>The equivalent stiffness.</returns>
    public static double SeriesSprings(double first, double second)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(first);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(second);
        return 1.0 / ((1.0 / first) + (1.0 / second));
    }

    /// <summary>Two springs in parallel add their stiffness.</summary>
    /// <param name="first">The first stiffness.</param>
    /// <param name="second">The second stiffness.</param>
    /// <returns>The equivalent stiffness.</returns>
    public static double ParallelSprings(double first, double second)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(first);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(second);
        return first + second;
    }

    /// <summary>The support reactions of a simply supported beam under a point load P at distance a from the left.</summary>
    /// <param name="load">The point load P.</param>
    /// <param name="span">The beam span L.</param>
    /// <param name="loadPosition">The load position a from the left.</param>
    /// <returns>The left and right reactions.</returns>
    public static (double Left, double Right) SimplySupportedBeamReactions(
        double load, double span, double loadPosition)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(span);
        if (loadPosition < 0.0 || loadPosition > span)
        {
            throw new ArgumentOutOfRangeException(nameof(loadPosition));
        }

        return (load * (span - loadPosition) / span, load * loadPosition / span);
    }
}

/// <summary>Chemical-engineering reactor facts.</summary>
public static class ChemicalEngineering
{
    /// <summary>The CSTR conversion for first-order kinetics: kτ/(1 + kτ).</summary>
    /// <param name="rateConstant">The rate constant k.</param>
    /// <param name="residenceTime">The residence time τ.</param>
    /// <returns>The conversion.</returns>
    public static double CstrConversion(double rateConstant, double residenceTime)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(rateConstant);
        ArgumentOutOfRangeException.ThrowIfNegative(residenceTime);
        var spaceTime = rateConstant * residenceTime;
        return spaceTime / (1.0 + spaceTime);
    }

    /// <summary>The residence time τ = V/Q.</summary>
    /// <param name="volume">The reactor volume V.</param>
    /// <param name="volumetricFlow">The volumetric flow rate Q.</param>
    /// <returns>The residence time.</returns>
    public static double ResidenceTime(double volume, double volumetricFlow)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(volume);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(volumetricFlow);
        return volume / volumetricFlow;
    }
}

/// <summary>Electrical-engineering AC impedance and resonance facts.</summary>
public static class ElectricalEngineering
{
    /// <summary>The impedance of a series RLC circuit at angular frequency ω.</summary>
    /// <param name="resistance">The resistance R.</param>
    /// <param name="inductance">The inductance L.</param>
    /// <param name="capacitance">The capacitance C.</param>
    /// <param name="angularFrequency">The angular frequency ω.</param>
    /// <returns>The complex impedance R + i(ωL − 1/(ωC)).</returns>
    public static Complex SeriesRlcImpedance(
        double resistance, double inductance, double capacitance, double angularFrequency)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(capacitance);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(angularFrequency);
        return new Complex(
            resistance,
            (angularFrequency * inductance) - (1.0 / (angularFrequency * capacitance)));
    }

    /// <summary>The resonant angular frequency 1/√(LC).</summary>
    /// <param name="inductance">The inductance L.</param>
    /// <param name="capacitance">The capacitance C.</param>
    /// <returns>The resonant angular frequency.</returns>
    public static double SeriesResonance(double inductance, double capacitance)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(inductance);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(capacitance);
        return 1.0 / Math.Sqrt(inductance * capacitance);
    }
}

/// <summary>Biomedical-engineering facts: body surface area and dosing relations.</summary>
public static class BiomedicalEngineering
{
    /// <summary>The Du Bois body surface area in square metres from height and mass.</summary>
    /// <param name="heightCentimetres">The body height in centimetres.</param>
    /// <param name="massKilograms">The body mass in kilograms.</param>
    /// <returns>The body surface area in m².</returns>
    public static double BodySurfaceArea(double heightCentimetres, double massKilograms)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(heightCentimetres);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(massKilograms);
        return 0.007184 * Math.Pow(heightCentimetres, 0.725) * Math.Pow(massKilograms, 0.425);
    }

    /// <summary>The clearance CL = k·V from the elimination rate and volume of distribution.</summary>
    /// <param name="eliminationRateConstant">The elimination rate constant k.</param>
    /// <param name="volumeOfDistribution">The volume of distribution V.</param>
    /// <returns>The clearance.</returns>
    public static double Clearance(double eliminationRateConstant, double volumeOfDistribution)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(eliminationRateConstant);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(volumeOfDistribution);
        return eliminationRateConstant * volumeOfDistribution;
    }
}

/// <summary>Operations-research facts: EOQ, M/M/1 queue and Little's law.</summary>
public static class OperationsResearch
{
    /// <summary>The economic order quantity √(2DS/H).</summary>
    /// <param name="annualDemand">Annual demand D.</param>
    /// <param name="orderCost">Ordering cost S.</param>
    /// <param name="holdingCost">Holding cost H.</param>
    /// <returns>The optimal order quantity.</returns>
    public static double EconomicOrderQuantity(double annualDemand, double orderCost, double holdingCost)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(annualDemand);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(orderCost);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(holdingCost);
        return Math.Sqrt(2.0 * annualDemand * orderCost / holdingCost);
    }

    /// <summary>The M/M/1 expected number in system L = λ/(μ − λ).</summary>
    /// <param name="arrivalRate">The arrival rate λ.</param>
    /// <param name="serviceRate">The service rate μ.</param>
    /// <returns>The expected number in the system.</returns>
    public static double QueueLength(double arrivalRate, double serviceRate)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(arrivalRate);
        if (serviceRate <= arrivalRate)
        {
            throw new ArgumentOutOfRangeException(nameof(serviceRate), "The queue must be stable.");
        }

        return arrivalRate / (serviceRate - arrivalRate);
    }

    /// <summary>Little's law: expected system count L = λ W.</summary>
    /// <param name="arrivalRate">The arrival rate λ.</param>
    /// <param name="averageTimeInSystem">The average time W.</param>
    /// <returns>The expected count in the system.</returns>
    public static double LittlesLaw(double arrivalRate, double averageTimeInSystem) =>
        arrivalRate * averageTimeInSystem;
}
