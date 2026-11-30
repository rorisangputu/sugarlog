namespace SugarLog.Domain.enums;

public sealed class GlucoseConfirmationPolicy
{
    // PROVISIONAL PROTOTYPE DEFAULTS ONLY:
    // Below 2.0 or above 20.0 mmol/L requires confirmation.
    // These values are derived from half and double the proposed default
    // status limits (4.0 and 10.0 mmol/L). They are NOT clinically validated.
    // TODO(clinician): review and approve these cutoffs before real users
    // rely on Sugar Log. Keep the cutoffs configurable; do not treat these
    // prototype defaults as fixed product requirements.
    public static GlucoseConfirmationPolicy PrototypeDefault { get; } =
        new(2.0m, 20.0m);

    public decimal LowConfirmationCutoffMmolL { get; }
    public decimal HighConfirmationCutoffMmolL { get; }

    public GlucoseConfirmationPolicy(
        decimal lowConfirmationCutoffMmolL,
        decimal highConfirmationCutoffMmolL)
    {
        if (lowConfirmationCutoffMmolL < 0 ||
            highConfirmationCutoffMmolL <= lowConfirmationCutoffMmolL)
        {
            throw new ArgumentException(
                "Confirmation cutoffs must be non-negative and the high cutoff must exceed the low cutoff.");
        }

        LowConfirmationCutoffMmolL = lowConfirmationCutoffMmolL;
        HighConfirmationCutoffMmolL = highConfirmationCutoffMmolL;
    }

    public GlucoseConfirmationDecision Evaluate(
        decimal value,
        GlucoseUnit unit,
        bool userConfirmed)
    {
        var valueMmolL = unit switch
        {
            GlucoseUnit.MmolPerLitre => value,
            GlucoseUnit.MgPerDecilitre =>
                value / GlucoseUnitConverter.MgDlPerMmolL,
            _ => throw new ArgumentOutOfRangeException(
                nameof(unit),
                unit,
                null)
        };

        var requiresConfirmation =
            valueMmolL < LowConfirmationCutoffMmolL ||
            valueMmolL > HighConfirmationCutoffMmolL;

        if (!requiresConfirmation)
        {
            return GlucoseConfirmationDecision.Accepted;
        }

        return userConfirmed
            ? GlucoseConfirmationDecision.AcceptedAfterConfirmation
            : GlucoseConfirmationDecision.ConfirmationRequired;
    }
}
