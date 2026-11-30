namespace SugarLog.Domain.enums;

public static class GlucosePlausibilityChecker
{
    public static GlucosePlausibilityResult Check(
        decimal value,
        GlucoseUnit unit,
        GlucosePlausibilityLimits limits)
    {
        ArgumentNullException.ThrowIfNull(limits);

        var valueMmolL = unit switch
        {
            GlucoseUnit.MmolPerLitre => value,
            GlucoseUnit.MgPerDecilitre =>
                value / GlucoseUnitConverter.MgDlPerMmolL,
            _ => throw new ArgumentOutOfRangeException(nameof(unit), unit, null)
        };

        if (valueMmolL < limits.MinimumMmolL)
        {
            return GlucosePlausibilityResult.BelowMinimum;
        }

        if (valueMmolL > limits.MaximumMmolL)
        {
            return GlucosePlausibilityResult.AboveMaximum;
        }

        return GlucosePlausibilityResult.Plausible;
    }

    public static GlucoseUnit? SuggestAlternateUnit(
    decimal value,
    GlucoseUnit enteredUnit,
    GlucosePlausibilityLimits limits)
    {
        if (Check(value, enteredUnit, limits) ==
            GlucosePlausibilityResult.Plausible)
        {
            return null;
        }

        var alternateUnit = enteredUnit switch
        {
            GlucoseUnit.MmolPerLitre => GlucoseUnit.MgPerDecilitre,
            GlucoseUnit.MgPerDecilitre => GlucoseUnit.MmolPerLitre,
            _ => throw new ArgumentOutOfRangeException(
                nameof(enteredUnit),
                enteredUnit,
                null)
        };

        return Check(value, alternateUnit, limits) ==
               GlucosePlausibilityResult.Plausible
            ? alternateUnit
            : null;
    }
}
