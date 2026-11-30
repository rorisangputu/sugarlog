using SugarLog.Domain.enums;

namespace SugarLog.Domain;

public sealed class GlucoseThresholds
{
    public static GlucoseThresholds Default { get; } = new(72, 180);

    public int LowMgDl { get; }
    public int HighMgDl { get; }

    public GlucoseThresholds(int lowMgDl, int highMgDl)
    {
        if (lowMgDl >= highMgDl)
        {
            throw new ArgumentException(
                "The low threshold must be less than the high threshold.",
                nameof(lowMgDl));
        }

        LowMgDl = lowMgDl;
        HighMgDl = highMgDl;
    }

    public GlucoseStatus Classify(int valueMgDl)
    {
        if (valueMgDl < LowMgDl)
        {
            return GlucoseStatus.Low;
        }

        if (valueMgDl > HighMgDl)
        {
            return GlucoseStatus.High;
        }

        return GlucoseStatus.InRange;
    }
}
