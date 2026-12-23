namespace DSAExperimentation.Domain.Science.Engineering;

/// <summary>Finite reactor and process-transport models.</summary>
public static class ProcessModels
{
    /// <summary>The plug-flow reactor concentration C = C₀ exp(−k τ).</summary>
    /// <param name="initialConcentration">The inlet concentration.</param>
    /// <param name="rateConstant">The nonnegative first-order rate constant.</param>
    /// <param name="residenceTime">The nonnegative residence time.</param>
    /// <returns>The outlet concentration.</returns>
    public static double PlugFlowConcentration(
        double initialConcentration, double rateConstant, double residenceTime)
    {
        if (initialConcentration < 0 || rateConstant < 0 || residenceTime < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(rateConstant));
        }

        return initialConcentration * Math.Exp(-rateConstant * residenceTime);
    }

    /// <summary>The CSTR first-order conversion kτ/(1+kτ).</summary>
    /// <param name="rateConstant">The nonnegative rate constant.</param>
    /// <param name="residenceTime">The nonnegative residence time.</param>
    /// <returns>The fractional conversion.</returns>
    public static double CstrConversion(double rateConstant, double residenceTime)
    {
        if (rateConstant < 0 || residenceTime < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(rateConstant));
        }

        var product = rateConstant * residenceTime;
        return product / (1 + product);
    }
}

/// <summary>Finite mechanical vibration and fluid-flow relations.</summary>
public static class MechanicalModels
{
    /// <summary>The natural frequency sqrt(k/m).</summary>
    /// <param name="stiffness">The positive stiffness k.</param>
    /// <param name="mass">The positive mass m.</param>
    /// <returns>The angular natural frequency.</returns>
    public static double NaturalFrequency(double stiffness, double mass)
    {
        if (stiffness <= 0 || mass <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(stiffness));
        }

        return Math.Sqrt(stiffness / mass);
    }

    /// <summary>The damping ratio c/(2√(km)).</summary>
    /// <param name="damping">The damping coefficient.</param>
    /// <param name="stiffness">The positive stiffness.</param>
    /// <param name="mass">The positive mass.</param>
    /// <returns>The damping ratio.</returns>
    public static double DampingRatio(double damping, double stiffness, double mass)
    {
        if (stiffness <= 0 || mass <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(stiffness));
        }

        return damping / (2 * Math.Sqrt(stiffness * mass));
    }

    /// <summary>The acceleration of a damped oscillator at a state.</summary>
    /// <param name="displacement">The displacement.</param>
    /// <param name="velocity">The velocity.</param>
    /// <param name="stiffness">The stiffness.</param>
    /// <param name="damping">The damping coefficient.</param>
    /// <param name="mass">The positive mass.</param>
    /// <returns>The acceleration.</returns>
    public static double Acceleration(
        double displacement, double velocity, double stiffness, double damping, double mass)
    {
        if (mass <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(mass));
        }

        return ((-stiffness * displacement) - (damping * velocity)) / mass;
    }

    /// <summary>The dynamic pressure 1/2 ρ v².</summary>
    /// <param name="density">The fluid density.</param>
    /// <param name="speed">The flow speed.</param>
    /// <returns>The dynamic pressure.</returns>
    public static double DynamicPressure(double density, double speed) =>
        0.5 * density * speed * speed;

    /// <summary>The Reynolds number ρ v D / μ.</summary>
    /// <param name="density">The fluid density.</param>
    /// <param name="speed">The flow speed.</param>
    /// <param name="diameter">The characteristic diameter.</param>
    /// <param name="viscosity">The positive dynamic viscosity.</param>
    /// <returns>The Reynolds number.</returns>
    public static double ReynoldsNumber(double density, double speed, double diameter, double viscosity)
    {
        if (viscosity <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(viscosity));
        }

        return density * speed * diameter / viscosity;
    }
}

/// <summary>Finite environmental dispersion and risk models.</summary>
public static class EnvironmentalModels
{
    /// <summary>The Gaussian-plume centerline concentration with ground reflection.</summary>
    /// <param name="emissionRate">The source emission rate.</param>
    /// <param name="windSpeed">The positive wind speed.</param>
    /// <param name="sigmaY">The positive crosswind dispersion.</param>
    /// <param name="sigmaZ">The positive vertical dispersion.</param>
    /// <param name="stackHeight">The stack height.</param>
    /// <returns>The concentration.</returns>
    public static double CenterlineConcentration(
        double emissionRate, double windSpeed, double sigmaY, double sigmaZ, double stackHeight)
    {
        if (emissionRate < 0 || windSpeed <= 0 || sigmaY <= 0 || sigmaZ <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(windSpeed));
        }

        return emissionRate / (Math.PI * windSpeed * sigmaY * sigmaZ)
            * Math.Exp(-(stackHeight * stackHeight) / (2 * sigmaZ * sigmaZ));
    }

    /// <summary>The hazard quotient exposure/referenceDose.</summary>
    /// <param name="exposure">The exposure concentration.</param>
    /// <param name="referenceDose">The positive reference dose.</param>
    /// <returns>The hazard quotient.</returns>
    public static double HazardQuotient(double exposure, double referenceDose)
    {
        if (referenceDose <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(referenceDose));
        }

        return exposure / referenceDose;
    }
}

/// <summary>Finite nuclear reactor-diffusion and criticality relations.</summary>
public static class NuclearModels
{
    /// <summary>The slab geometric buckling π/a.</summary>
    /// <param name="thickness">The positive slab thickness a.</param>
    /// <returns>The geometric buckling B.</returns>
    public static double SlabBuckling(double thickness)
    {
        if (thickness <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(thickness));
        }

        return Math.PI / thickness;
    }

    /// <summary>The one-group multiplication factor νΣf/(Σa + D B²).</summary>
    /// <param name="neutronsPerFission">ν, the fission neutron yield.</param>
    /// <param name="fissionCrossSection">Σf, the fission cross-section.</param>
    /// <param name="absorptionCrossSection">Σa, the absorption cross-section.</param>
    /// <param name="diffusionCoefficient">D, the diffusion coefficient.</param>
    /// <param name="buckling">B, the geometric buckling.</param>
    /// <returns>The effective multiplication factor.</returns>
    public static double MultiplicationFactor(
        double neutronsPerFission, double fissionCrossSection, double absorptionCrossSection,
        double diffusionCoefficient, double buckling)
    {
        var denominator = absorptionCrossSection + (diffusionCoefficient * buckling * buckling);
        if (denominator <= 0)
        {
            throw new ArgumentException("The loss denominator must be positive.");
        }

        return neutronsPerFission * fissionCrossSection / denominator;
    }
}

/// <summary>Finite biomedical imaging and compartment-model witnesses.</summary>
public static class BiomedicalModels
{
    /// <summary>The Beer-Lambert transmitted intensity I = I₀ exp(−μ x).</summary>
    /// <param name="incidentIntensity">The incident intensity.</param>
    /// <param name="attenuationCoefficient">The nonnegative attenuation coefficient.</param>
    /// <param name="thickness">The nonnegative thickness.</param>
    /// <returns>The transmitted intensity.</returns>
    public static double BeerLambertIntensity(
        double incidentIntensity, double attenuationCoefficient, double thickness)
    {
        if (incidentIntensity < 0 || attenuationCoefficient < 0 || thickness < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(thickness));
        }

        return incidentIntensity * Math.Exp(-attenuationCoefficient * thickness);
    }

    /// <summary>One explicit step of a one-compartment concentration balance.</summary>
    /// <param name="concentration">The current concentration.</param>
    /// <param name="clearance">The clearance rate.</param>
    /// <param name="volume">The positive compartment volume.</param>
    /// <param name="productionRate">The production rate.</param>
    /// <param name="dt">The positive time step.</param>
    /// <returns>The next concentration.</returns>
    public static double OneCompartmentStep(
        double concentration, double clearance, double volume, double productionRate, double dt)
    {
        if (volume <= 0 || dt <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(volume));
        }

        return concentration + (dt * (productionRate - (clearance * concentration)) / volume);
    }
}
