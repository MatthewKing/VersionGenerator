using System;

namespace VersionGenerator;

/// <summary>
/// Provides functionality to generate type-A versions.
/// </summary>
public static class VersionTypeA
{
    /// <summary>
    /// Gets the type-A version epoch.
    /// </summary>
    private static DateTimeOffset Epoch { get; } = new DateTimeOffset(2000, 1, 1, 0, 0, 0, 0, TimeSpan.Zero);

    /// <summary>
    /// Generates a new type-A version.
    /// </summary>
    /// <param name="timestamp">The timestamp to be encoded in the version number.</param>
    /// <param name="major">The major version.</param>
    /// <param name="minor">The minor version.</param>
    /// <returns>A type-A version.</returns>
    public static Version GenerateFromTimestamp(DateTimeOffset timestamp, int major, int minor)
    {
        var utcTimestamp = timestamp.ToUniversalTime();

        // Both parts are rounded down (not to nearest), so that the build part only changes
        // at midnight UTC, which is the same moment that the revision part resets.
        var daysPart = Math.Floor((utcTimestamp - Epoch).TotalDays);
        var secondsPart = Math.Floor(utcTimestamp.TimeOfDay.TotalSeconds / 2);

        return new Version(
            major: major,
            minor: minor,
            build: (int)daysPart,
            revision: (int)secondsPart);
    }
}
