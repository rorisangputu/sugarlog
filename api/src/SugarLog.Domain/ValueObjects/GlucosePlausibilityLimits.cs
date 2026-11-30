namespace SugarLog.Domain;

public sealed class GlucosePlausibilityLimits
{
    public static GlucosePlausibilityLimits ProposedDefault { get; } =
        new(1.0m, 40.0m);

    public decimal MinimumMmolL { get; }
    public decimal MaximumMmolL { get; }

    public GlucosePlausibilityLimits(decimal minimumMmolL, decimal maximumMmolL)
    {
        if (minimumMmolL < 0 || maximumMmolL <= minimumMmolL)
        {
            throw new ArgumentException(
                "Plausibility limits must be non-negative and the maximum must be greater than the minimum.");
        }

        MinimumMmolL = minimumMmolL;
        MaximumMmolL = maximumMmolL;
    }
}
