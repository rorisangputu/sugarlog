using SugarLog.Domain.enums;
using Xunit;

namespace SugarLog.Domain.Tests;

public class GlucosePlausibilityCheckerTests
{
    [Theory]
    [InlineData(0.5, GlucoseUnit.MmolPerLitre, GlucosePlausibilityResult.BelowMinimum)]
    [InlineData(1.0, GlucoseUnit.MmolPerLitre, GlucosePlausibilityResult.Plausible)]
    [InlineData(40.0, GlucoseUnit.MmolPerLitre, GlucosePlausibilityResult.Plausible)]
    [InlineData(45.0, GlucoseUnit.MmolPerLitre, GlucosePlausibilityResult.AboveMaximum)]
    [InlineData(17.0, GlucoseUnit.MgPerDecilitre, GlucosePlausibilityResult.BelowMinimum)]
    [InlineData(18.0, GlucoseUnit.MgPerDecilitre, GlucosePlausibilityResult.Plausible)]
    [InlineData(720.0, GlucoseUnit.MgPerDecilitre, GlucosePlausibilityResult.Plausible)]
    [InlineData(721.0, GlucoseUnit.MgPerDecilitre, GlucosePlausibilityResult.AboveMaximum)]
    [InlineData(-1.0, GlucoseUnit.MmolPerLitre, GlucosePlausibilityResult.BelowMinimum)]
    [InlineData(-18.0, GlucoseUnit.MgPerDecilitre, GlucosePlausibilityResult.BelowMinimum)]
    public void Check_ClassifiesValuesAgainstLimits(
        double value,
        GlucoseUnit unit,
        GlucosePlausibilityResult expected)
    {
        var result = GlucosePlausibilityChecker.Check(
            (decimal)value,
            unit,
            GlucosePlausibilityLimits.ProposedDefault);

        Assert.Equal(expected, result);
    }

    [Fact]
    public void Check_UsesCustomLimits()
    {
        var limits = new GlucosePlausibilityLimits(2.0m, 30.0m);

        var result = GlucosePlausibilityChecker.Check(
            1.5m,
            GlucoseUnit.MmolPerLitre,
            limits);

        Assert.Equal(GlucosePlausibilityResult.BelowMinimum, result);
    }

    [Theory]
    [InlineData(-1.0, 40.0)]
    [InlineData(40.0, 40.0)]
    public void Limits_WhenInvalid_ThrowArgumentException(
        double minimumMmolL,
        double maximumMmolL)
    {
        Assert.Throws<ArgumentException>(
            () => new GlucosePlausibilityLimits(
                (decimal)minimumMmolL,
                (decimal)maximumMmolL));
    }

    [Theory]
    [InlineData(122.0, GlucoseUnit.MmolPerLitre, GlucoseUnit.MgPerDecilitre)]
    [InlineData(6.8, GlucoseUnit.MgPerDecilitre, GlucoseUnit.MmolPerLitre)]
    public void SuggestAlternateUnit_WhenOtherUnitIsPlausible_ReturnsSuggestion(
    double value,
    GlucoseUnit enteredUnit,
    GlucoseUnit expectedUnit)
    {
        var suggestion = GlucosePlausibilityChecker.SuggestAlternateUnit(
            (decimal)value,
            enteredUnit,
            GlucosePlausibilityLimits.ProposedDefault);

        Assert.NotNull(suggestion);
        Assert.Equal(expectedUnit, suggestion.Value);
    }

    [Theory]
    [InlineData(6.8, GlucoseUnit.MmolPerLitre)]
    [InlineData(0.5, GlucoseUnit.MmolPerLitre)]
    public void SuggestAlternateUnit_WhenNoCorrectionFits_ReturnsNull(
        double value,
        GlucoseUnit enteredUnit)
    {
        var suggestion = GlucosePlausibilityChecker.SuggestAlternateUnit(
            (decimal)value,
            enteredUnit,
            GlucosePlausibilityLimits.ProposedDefault);

        Assert.Null(suggestion);
    }
}
