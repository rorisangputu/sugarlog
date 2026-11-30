namespace SugarLog.Domain.Entities;

public sealed class GlucoseReading
{
    private GlucoseReading()
    {
    }

    public GlucoseReading(
        Guid patientProfileId,
        Guid clientReadingId,
        GlucoseMeasurement measurement,
        GlucoseReadingTime readingTime)
    {
        if (patientProfileId == Guid.Empty)
        {
            throw new ArgumentException(
                "A patient profile ID is required.",
                nameof(patientProfileId));
        }

        if (clientReadingId == Guid.Empty)
        {
            throw new ArgumentException(
                "A client reading ID is required.",
                nameof(clientReadingId));
        }

        ArgumentNullException.ThrowIfNull(measurement);
        ArgumentNullException.ThrowIfNull(readingTime);

        Id = Guid.NewGuid();
        PatientProfileId = patientProfileId;
        ClientReadingId = clientReadingId;
        EnteredValue = measurement.EnteredValue;
        EnteredUnit = measurement.EnteredUnit;
        CanonicalValueMgDl = measurement.CanonicalValueMgDl;
        MeasuredAtUtc = readingTime.MeasuredAtUtc;
        RecordedAtUtc = readingTime.RecordedAtUtc;
    }

    public Guid Id { get; private set; }
    public Guid PatientProfileId { get; private set; }
    public Guid ClientReadingId { get; private set; }

    public decimal EnteredValue { get; private set; }
    public GlucoseUnit EnteredUnit { get; private set; }
    public int CanonicalValueMgDl { get; private set; }

    public DateTimeOffset MeasuredAtUtc { get; private set; }
    public DateTimeOffset RecordedAtUtc { get; private set; }

    public bool IsDeleted { get; private set; }

    public void SoftDelete()
    {
        IsDeleted = true;
    }
}
