using SugarLog.Domain;
using SugarLog.Domain.enums;
using Xunit;

namespace SugarLog.Domain.Tests;

public class GlucoseThresholdsTests
{
    [Theory]
    [InlineData(71, GlucoseStatus.Low)]
    [InlineData(72, GlucoseStatus.InRange)]
    [InlineData(180, GlucoseStatus.InRange)]
    [InlineData(181, GlucoseStatus.High)]
    public void DefaultThresholds_ClassifyBoundaryValues(
        int valueMgDl,
        GlucoseStatus expected)
    {
        var result = GlucoseThresholds.Default.Classify(valueMgDl);

        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData(99, GlucoseStatus.Low)]
    [InlineData(100, GlucoseStatus.InRange)]
    [InlineData(200, GlucoseStatus.InRange)]
    [InlineData(201, GlucoseStatus.High)]
    public void CustomThresholds_ClassifyUsingProvidedLimits(
        int valueMgDl,
        GlucoseStatus expected)
    {
        var thresholds = new GlucoseThresholds(100, 200);

        var result = thresholds.Classify(valueMgDl);

        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData(180, 180)]
    [InlineData(181, 180)]
    public void Constructor_WhenLowIsNotBelowHigh_ThrowsArgumentException(
        int lowMgDl,
        int highMgDl)
    {
        var exception = Assert.Throws<ArgumentException>(
            () => new GlucoseThresholds(lowMgDl, highMgDl));

        Assert.Contains(
            "The low threshold must be less than the high threshold.",
            exception.Message);
    }
}
