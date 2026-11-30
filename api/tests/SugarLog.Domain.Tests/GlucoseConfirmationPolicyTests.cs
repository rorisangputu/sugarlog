using SugarLog.Domain.enums;
using Xunit;

namespace SugarLog.Domain.Tests;

public class GlucoseConfirmationPolicyTests
{
    [Theory]
    [InlineData(1.5, GlucoseUnit.MmolPerLitre)]
    [InlineData(25.0, GlucoseUnit.MmolPerLitre)]
    [InlineData(378.0, GlucoseUnit.MgPerDecilitre)]
    public void Evaluate_WhenAboveOrBelowCutoffWithoutConfirmation_RequiresConfirmation(
        double value,
        GlucoseUnit unit)
    {
        var decision = GlucoseConfirmationPolicy.PrototypeDefault.Evaluate(
            (decimal)value,
            unit,
            userConfirmed: false);

        Assert.Equal(
            GlucoseConfirmationDecision.ConfirmationRequired,
            decision);
    }

    [Fact]
    public void Evaluate_WhenExtremeValueIsConfirmed_AcceptsAfterConfirmation()
    {
        var decision = GlucoseConfirmationPolicy.PrototypeDefault.Evaluate(
            25.0m,
            GlucoseUnit.MmolPerLitre,
            userConfirmed: true);

        Assert.Equal(
            GlucoseConfirmationDecision.AcceptedAfterConfirmation,
            decision);
    }

    [Fact]
    public void Evaluate_WhenValueIsWithinCutoffs_AcceptsWithoutConfirmation()
    {
        var decision = GlucoseConfirmationPolicy.PrototypeDefault.Evaluate(
            6.8m,
            GlucoseUnit.MmolPerLitre,
            userConfirmed: false);

        Assert.Equal(GlucoseConfirmationDecision.Accepted, decision);
    }

    [Fact]
    public void Evaluate_UsesConfiguredCutoffs()
    {
        var policy = new GlucoseConfirmationPolicy(
            lowConfirmationCutoffMmolL: 3.0m,
            highConfirmationCutoffMmolL: 15.0m);

        var decision = policy.Evaluate(
            2.5m,
            GlucoseUnit.MmolPerLitre,
            userConfirmed: false);

        Assert.Equal(
            GlucoseConfirmationDecision.ConfirmationRequired,
            decision);
    }
}
