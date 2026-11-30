namespace SugarLog.Domain;

public sealed record GlucoseReadingTime
{
    public DateTimeOffset MeasuredAtUtc { get; }
    public DateTimeOffset RecordedAtUtc { get; }

    public GlucoseReadingTime(
        DateTimeOffset measuredAt,
        DateTimeOffset recordedAt)
    {
        MeasuredAtUtc = measuredAt.ToUniversalTime();
        RecordedAtUtc = recordedAt.ToUniversalTime();
    }

    public DateTimeOffset MeasuredAtIn(TimeZoneInfo timeZone)
    {
        ArgumentNullException.ThrowIfNull(timeZone);

        return TimeZoneInfo.ConvertTime(MeasuredAtUtc, timeZone);
    }

    public DateTimeOffset RecordedAtIn(TimeZoneInfo timeZone)
    {
        ArgumentNullException.ThrowIfNull(timeZone);

        return TimeZoneInfo.ConvertTime(RecordedAtUtc, timeZone);
    }
}
