using DSAExperimentation.Values.Quantities;

namespace DSAExperimentation.Domain.Science.Quantities;

// Each kind says how it follows from others. The first mark is its definition. The others are further ways to reach it,
// and the build fails when one of them has other units. The operators between the kinds are written from these lines.

// Space and time.
/// <summary>How much of a surface there is.</summary>
[Product<Length, Length>]
public readonly partial struct Area;

/// <summary>How much space something takes up.</summary>
[Product<Area, Length>]
public readonly partial struct Volume;

/// <summary>How a cross-section resists bending.</summary>
[Product<Area, Area>]
public readonly partial struct SecondMomentOfArea;

/// <summary>How often or how strongly something happens along a length: a wave number, or an attenuation.</summary>
[Reciprocal<Length>]
public readonly partial struct SpatialRate;

/// <summary>How often or how fast something happens in a time: a frequency, or the rate of a decay.</summary>
[Reciprocal<Duration>]
public readonly partial struct Rate;

/// <summary>The acceleration for each length away from rest, which sets how fast something swings.</summary>
[Product<Rate, Rate>]
[Quotient<Acceleration, Length>]
public readonly partial struct RateSquared;

/// <summary>A duration times a duration.</summary>
[Product<Duration, Duration>]
[Reciprocal<RateSquared>]
[Product<Inductance, Capacitance>]
public readonly partial struct DurationSquared;

/// <summary>How fast something moves.</summary>
[Quotient<Length, Duration>]
[Product<Length, Rate>]
[Product<AngularVelocity, Radius>]
public readonly partial struct Velocity;

/// <summary>How fast a velocity changes.</summary>
[Quotient<Velocity, Duration>]
[Product<Velocity, Rate>]
public readonly partial struct Acceleration;

/// <summary>How fast something turns.</summary>
[Quotient<Angle, Duration>]
[Product<Angle, Rate>]
public readonly partial struct AngularVelocity;

/// <summary>The length of arc for each angle, which is also the arm that a force turns something by.</summary>
[Quotient<Length, Angle>]
public readonly partial struct Radius;

/// <summary>How fast something spreads out over an area.</summary>
[Quotient<Area, Duration>]
[Product<Velocity, Length>]
public readonly partial struct Diffusivity;

/// <summary>How much volume passes in a time.</summary>
[Quotient<Volume, Duration>]
[Product<Volume, Rate>]
[Product<Area, Velocity>]
public readonly partial struct VolumeFlow;

// Mass and motion.
/// <summary>How much mass there is in a volume.</summary>
[Quotient<Mass, Volume>]
public readonly partial struct Density;

/// <summary>How much mass passes in a time.</summary>
[Quotient<Mass, Duration>]
[Product<Mass, Rate>]
[Product<Density, VolumeFlow>]
public readonly partial struct MassFlow;

/// <summary>How much mass passes through an area in a time.</summary>
[Quotient<MassFlow, Area>]
[Product<Density, Velocity>]
public readonly partial struct MassFlux;

/// <summary>How much motion something has.</summary>
[Product<Mass, Velocity>]
public readonly partial struct Momentum;

/// <summary>What changes a momentum.</summary>
[Product<Mass, Acceleration>]
[Quotient<Momentum, Duration>]
[Product<Pressure, Area>]
public readonly partial struct Force;

/// <summary>The force for each length that something is stretched by.</summary>
[Quotient<Force, Length>]
[Product<Mass, RateSquared>]
public readonly partial struct Stiffness;

/// <summary>The force for each velocity that something is slowed by.</summary>
[Quotient<Force, Velocity>]
[Quotient<Stiffness, Rate>]
public readonly partial struct Damping;

/// <summary>The force on an area.</summary>
[Quotient<Force, Area>]
[Product<MassFlux, Velocity>]
public readonly partial struct Pressure;

/// <summary>How strongly a fluid resists being sheared.</summary>
[Product<Pressure, Duration>]
[Product<MassFlux, Length>]
public readonly partial struct Viscosity;

/// <summary>How much fluid passes in a time for each difference in pressure.</summary>
[Quotient<VolumeFlow, Pressure>]
[Quotient<Volume, Viscosity>]
public readonly partial struct HydraulicConductance;

// Energy.
/// <summary>The work that a force does along a length.</summary>
[Product<Force, Length>]
[Product<Action, Rate>]
[Product<Momentum, Velocity>]
[Product<Pressure, Volume>]
public readonly partial struct Energy;

/// <summary>How strongly a force turns something. Its unit in the SI is that of energy, and it is not an energy.</summary>
[Product<Force, Radius>]
[Quotient<Energy, Angle>]
public readonly partial struct Torque;

/// <summary>How much energy passes in a time.</summary>
[Quotient<Energy, Duration>]
[Product<Energy, Rate>]
[Product<Force, Velocity>]
[Product<Torque, AngularVelocity>]
public readonly partial struct Power;

/// <summary>How much energy passes through an area in a time.</summary>
[Quotient<Power, Area>]
public readonly partial struct EnergyFlux;

/// <summary>An energy times how long it lasts, which is what quanta come in.</summary>
[Product<Energy, Duration>]
[Product<Momentum, Length>]
public readonly partial struct Action;

/// <summary>The energy of each mass, such as the depth of a gravitational field.</summary>
[Quotient<Energy, Mass>]
[Product<Velocity, Velocity>]
[Product<Acceleration, Length>]
public readonly partial struct SpecificEnergy;

/// <summary>How strongly a mass attracts others.</summary>
[Product<SpecificEnergy, Length>]
[Product<Volume, RateSquared>]
public readonly partial struct GravitationalParameter;

/// <summary>How strongly each mass attracts others.</summary>
[Quotient<GravitationalParameter, Mass>]
public readonly partial struct GravitationalCoupling;

// Heat and amounts.
/// <summary>The energy for each kelvin that something warms by.</summary>
[Quotient<Energy, Temperature>]
public readonly partial struct HeatCapacity;

/// <summary>How much heat passes in a time for each kelvin of difference.</summary>
[Quotient<Power, Temperature>]
[Product<HeatCapacity, Rate>]
public readonly partial struct ThermalConductance;

/// <summary>How well a material conducts heat, whatever its shape.</summary>
[Quotient<ThermalConductance, Length>]
public readonly partial struct ThermalConductivity;

/// <summary>How many particles one mole has.</summary>
[Reciprocal<Amount>]
public readonly partial struct ParticlesPerAmount;

/// <summary>The energy for each kelvin and each mole.</summary>
[Quotient<HeatCapacity, Amount>]
[Product<HeatCapacity, ParticlesPerAmount>]
public readonly partial struct MolarHeatCapacity;

/// <summary>The energy of each mole.</summary>
[Quotient<Energy, Amount>]
[Product<MolarHeatCapacity, Temperature>]
public readonly partial struct MolarEnergy;

/// <summary>How many moles there are in a volume.</summary>
[Quotient<Amount, Volume>]
public readonly partial struct AmountConcentration;

/// <summary>How many moles pass in a time.</summary>
[Quotient<Amount, Duration>]
[Product<VolumeFlow, AmountConcentration>]
public readonly partial struct AmountFlow;

// Electricity.
/// <summary>How much electricity there is.</summary>
[Product<Current, Duration>]
public readonly partial struct Charge;

/// <summary>The energy of each charge.</summary>
[Quotient<Energy, Charge>]
[Quotient<Power, Current>]
public readonly partial struct Voltage;

/// <summary>How fast a voltage changes.</summary>
[Quotient<Voltage, Duration>]
[Product<Voltage, Rate>]
public readonly partial struct VoltageRate;

/// <summary>The voltage for each current.</summary>
[Quotient<Voltage, Current>]
[Product<Inductance, Rate>]
public readonly partial struct Resistance;

/// <summary>The current for each voltage.</summary>
[Reciprocal<Resistance>]
[Quotient<Current, Voltage>]
[Product<Capacitance, Rate>]
public readonly partial struct Conductance;

/// <summary>The voltage for each current gained in a time.</summary>
[Product<Resistance, Duration>]
public readonly partial struct Inductance;

/// <summary>The charge for each voltage.</summary>
[Quotient<Charge, Voltage>]
[Product<Conductance, Duration>]
public readonly partial struct Capacitance;
