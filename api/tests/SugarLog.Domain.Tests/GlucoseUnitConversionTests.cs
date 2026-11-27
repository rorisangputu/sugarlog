using SugarLog.Domain;
using Xunit;

namespace SugarLog.Domain.Tests;

public class GlucoseUnitConversionTests
{
    [Fact]
    public void ToMgDl_WhenGivenMmolL_ConvertsToCanonicalValue()
    {
        var result = GlucoseUnitConverter.ToMgDl(6.8m);

        Assert.Equal(122, result);
    }

    [Fact]
    public void ToMmolL_WhenGivenMgDl_ConvertsToOneDecimalPlace()
    {
        var result = GlucoseUnitConverter.ToMmolL(122);

        Assert.Equal(6.8m, result);
    }
    
    [Theory]
    [InlineData(3.9)]
    [InlineData(6.83)]
    [InlineData(9.96)]
    [InlineData(25.0)]
    public void ConvertMmolLToMgDlAndBack_StaysWithinOneDisplayStep(
    double originalMmolL)
    {
        var canonicalMgDl =
            GlucoseUnitConverter.ToMgDl((decimal)originalMmolL);

        var displayedMmolL =
            GlucoseUnitConverter.ToMmolL(canonicalMgDl);

        var difference =
            Math.Abs(displayedMmolL - (decimal)originalMmolL);

        Assert.True(
            difference <= 0.1m,
            $"Expected round-trip error to be at most 0.1 mmol/L, but it was {difference}.");
    }
}