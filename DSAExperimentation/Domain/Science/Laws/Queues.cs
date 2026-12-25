using DSAExperimentation.Domain.Science.Quantities;
using DSAExperimentation.Values.Quantities;

namespace DSAExperimentation.Domain.Science.Laws;

/// <summary>The lines that form where customers come and are served one by one, both at random times.</summary>
public static class Queues
{
    /// <summary>How many customers there are on average, with the one who is being served.</summary>
    /// <param name="arrival">How often one comes.</param>
    /// <param name="service">How often one would be served if there were always somebody.</param>
    /// <returns>The number. Divided by the arrivals it is how long each one stays.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Customers come as fast as they are served, and the line grows for ever.</exception>
    public static double MeanLength(Quantity<Rate, double> arrival, Quantity<Rate, double> service)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(arrival.Value, nameof(arrival));
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(service.Value, arrival.Value, nameof(service));

        return arrival / (service - arrival);
    }
}
