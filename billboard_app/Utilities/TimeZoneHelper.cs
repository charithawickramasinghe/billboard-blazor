namespace billboard_app.Utilities;

public static class TimeZoneHelper
{
    private static readonly IReadOnlyList<string> TimeZones =
        Array.AsReadOnly(
            TimeZoneInfo.GetSystemTimeZones()
                .Select(x => x.HasIanaId
                    ? x.Id
                    : TimeZoneInfo.TryConvertWindowsIdToIanaId(
                        x.Id, out var ianaId)
                        ? ianaId
                        : null)
                .OfType<string>()
                .Append("UTC")
                .Distinct(StringComparer.Ordinal)
                .OrderBy(x => x, StringComparer.Ordinal)
                .ToArray());

    public static IReadOnlyList<string> GetIanaTimeZones()
    {
        return TimeZones;
    }
}