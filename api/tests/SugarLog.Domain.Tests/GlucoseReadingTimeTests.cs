using SugarLog.Domain;
using Xunit;

namespace SugarLog.Domain.Tests;

public class GlucoseReadingTimeTests
{
    [Fact]
    public void Constructor_NormalizesMeasuredAndRecordedTimesToUtc()
    {
        var measuredAt = new DateTimeOffset(
            2026, 11, 20, 8, 0, 0, TimeSpan.FromHours(2));
        var recordedAt = measuredAt.AddHours(1);

        var readingTime = new GlucoseReadingTime(measuredAt, recordedAt);

        Assert.Equal(
            new DateTimeOffset(2026, 11, 20, 6, 0, 0, TimeSpan.Zero),
            readingTime.MeasuredAtUtc);
        Assert.Equal(
            new DateTimeOffset(2026, 11, 20, 7, 0, 0, TimeSpan.Zero),
            readingTime.RecordedAtUtc);
        Assert.Equal(
            TimeSpan.FromHours(1),
            readingTime.RecordedAtUtc - readingTime.MeasuredAtUtc);
    }

    [Fact]
    public void MeasuredAtIn_SameInstantInDifferentTimeZones_KeepsUtcAndChangesLocalTime()
    {
        var measuredAt = new DateTimeOffset(
            2026, 11, 20, 8, 0, 0, TimeSpan.FromHours(2));

        var readingTime = new GlucoseReadingTime(measuredAt, measuredAt);

        var utcPlusTwo = TimeZoneInfo.CreateCustomTimeZone(
            "UTC+02",
            TimeSpan.FromHours(2),
            "UTC+02",
            "UTC+02");

        var utcMinusFive = TimeZoneInfo.CreateCustomTimeZone(
            "UTC-05",
            TimeSpan.FromHours(-5),
            "UTC-05",
            "UTC-05");

        var eastTime = readingTime.MeasuredAtIn(utcPlusTwo);
        var westTime = readingTime.MeasuredAtIn(utcMinusFive);

        Assert.Equal(eastTime.UtcDateTime, westTime.UtcDateTime);
        Assert.NotEqual(eastTime.DateTime, westTime.DateTime);
        Assert.Equal(TimeSpan.FromHours(2), eastTime.Offset);
        Assert.Equal(TimeSpan.FromHours(-5), westTime.Offset);
    }
}
