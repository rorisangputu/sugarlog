namespace SugarLog.Domain;

public enum GlucoseUnit
{
    MmolPerLitre,
    MgPerDecilitre
}

public sealed record GlucoseMeasurement(
    decimal EnteredValue,
    GlucoseUnit EnteredUnit,
    int CanonicalValueMgDl)
{
    public static GlucoseMeasurement FromEnteredValue(
        decimal value,
        GlucoseUnit unit)
    {
        var canonicalValueMgDl = unit switch
        {
            GlucoseUnit.MmolPerLitre =>
                GlucoseUnitConverter.ToMgDl(value),

            GlucoseUnit.MgPerDecilitre =>
                decimal.ToInt32(
                    decimal.Round(value, 0, MidpointRounding.AwayFromZero)),

            _ => throw new ArgumentOutOfRangeException(
                nameof(unit),
                unit,
                "Unsupported glucose unit.")
        };

        return new GlucoseMeasurement(value, unit, canonicalValueMgDl);
    }
}
