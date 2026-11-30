using SugarLog.Domain;
using Xunit;

namespace SugarLog.Domain.Tests;

public class GlucoseMeasurementTests
{
    [Fact]
    public void FromEnteredValue_WhenMmolL_PreservesInputAndStoresCanonicalMgDl()
    {
        var measurement = GlucoseMeasurement.FromEnteredValue(
            6.8m,
            GlucoseUnit.MmolPerLitre);

        Assert.Equal(6.8m, measurement.EnteredValue);
        Assert.Equal(GlucoseUnit.MmolPerLitre, measurement.EnteredUnit);
        Assert.Equal(122, measurement.CanonicalValueMgDl);
    }

    [Fact]
    public void FromEnteredValue_WhenMgDl_PreservesInputUnitAndCanonicalValue()
    {
        var measurement = GlucoseMeasurement.FromEnteredValue(
            122m,
            GlucoseUnit.MgPerDecilitre);

        Assert.Equal(122m, measurement.EnteredValue);
        Assert.Equal(GlucoseUnit.MgPerDecilitre, measurement.EnteredUnit);
        Assert.Equal(122, measurement.CanonicalValueMgDl);
    }
}
