namespace SugarLog.Domain;

public static class GlucoseUnitConverter
{
    public const decimal MgDlPerMmolL = 18m;

    public static int ToMgDl(decimal mmolL)
    {
        var mgDl = mmolL * MgDlPerMmolL;

        return decimal.ToInt32(
            decimal.Round(mgDl, 0, MidpointRounding.AwayFromZero));
    }

    public static decimal ToMmolL(int mgDl)
    {
        return decimal.Round(
            mgDl / MgDlPerMmolL,
            1,
            MidpointRounding.AwayFromZero);
    }
}
