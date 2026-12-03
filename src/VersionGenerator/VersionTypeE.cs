using System;

namespace VersionGenerator;

/// <summary>
/// Provides functionality to generate type-E versions.
/// </summary>
public static class VersionTypeE
{
    /// <summary>
    /// Gets the maximum amount of time after the epoch that can be represented by a type-E version (just under 16 years).
    /// </summary>
    public static TimeSpan MaximumTimeSinceEpoch { get; } = TimeSpan.FromSeconds(16_777_215 * 30.0);

    /// <summary>
    /// Generates a new type-E version.
    /// </summary>
    /// <param name="timestamp">The timestamp to be encoded in the version number.</param>
    /// <param name="major">The major version.</param>
    /// <param name="epoch">The major version epoch.</param>
    /// <returns>A type-E version.</returns>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="timestamp"/> is earlier than <paramref name="epoch"/>,
    /// or is more than <see cref="MaximumTimeSinceEpoch"/> later than <paramref name="epoch"/>.
    /// </exception>
    public static Version GenerateFromTimestamp(DateTimeOffset timestamp, int major, DateTimeOffset epoch)
    {
        // There are 31,556,926 seconds in a year.
        // We have 24 bits to represent the value, so 16,777,216 possible values.
        // If we let each value represent a 30 second interval, then we can represent just under 16 years.
        // This is enough for each major version!
        // The epoch should be bumped for each major version.

        var utcTimestamp = timestamp.ToUniversalTime();
        var timeSinceEpoch = utcTimestamp - epoch;

        if (timeSinceEpoch < TimeSpan.Zero)
        {
            throw new ArgumentOutOfRangeException(nameof(timestamp), "The timestamp must not be earlier than the epoch.");
        }

        if (timeSinceEpoch > MaximumTimeSinceEpoch)
        {
            throw new ArgumentOutOfRangeException(nameof(timestamp), "The timestamp is too far past the epoch to be represented (the limit is just under 16 years).");
        }

        var intervalsSinceEpoch = Convert.ToInt32(timeSinceEpoch.TotalSeconds / 30.0);

        var sixteenBitLSB = (ushort)(intervalsSinceEpoch & 0xFFFF);
        var eightBitMSB = (byte)((intervalsSinceEpoch >> 16) & 0xFF);

        return new Version(
            major: major,
            minor: eightBitMSB,
            build: sixteenBitLSB);
    }
}
