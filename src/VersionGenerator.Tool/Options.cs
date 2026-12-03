using System;
using System.CommandLine;
using System.CommandLine.Parsing;
using System.Linq;

namespace VersionGenerator.Tool;

internal static class Options
{
    public static Option<int> MajorVersion()
    {
        return new Option<int>("--major", "-x")
        {
            Description = "Major version X => (X.y.z)",
            DefaultValueFactory = _ => 1,
        };
    }

    public static Option<int> MinorVersion()
    {
        return new Option<int>("--minor", "-y")
        {
            Description = "Minor version Y => (x.Y.z)",
            DefaultValueFactory = _ => 0,
        };
    }

    public static Option<DateTimeOffset> Epoch()
    {
        return new Option<DateTimeOffset>("--epoch", "-e")
        {
            Description = "Epoch timestamp (\"now\", or \"yyyy\", or \"yyyy-MM-ddZ\", or \"yyyy-MM-ddTHH:mm:ssZ\")",
            CustomParser = ParseTimestamp,
            Required = true,
        };
    }

    public static Option<DateTimeOffset> Timestamp()
    {
        return new Option<DateTimeOffset>("--timestamp", "-t")
        {
            // The default is applied by GetTimestampOrNow rather than a DefaultValueFactory,
            // so that help shows "now" instead of the time at which help was rendered.
            Description = "Timestamp (\"now\", or \"git:<PATH>\", or \"yyyy-MM-ddTHH:mm:ssZ\") [default: now]",
            CustomParser = result =>
            {
                var timestamp = ParseTimestamp(result);

                // Only validate the year if the value parsed successfully.
                if (!result.Errors.Any() && timestamp.Year < 2000)
                {
                    result.AddError("This version format is only valid for dates in the year 2000 and later.");
                }

                return timestamp;
            },
        };
    }

    public static DateTimeOffset GetTimestampOrNow(this ParseResult parseResult, Option<DateTimeOffset> timestampOption)
    {
        return parseResult.GetResult(timestampOption) is null
            ? DateTimeOffset.UtcNow
            : parseResult.GetValue(timestampOption);
    }

    private static DateTimeOffset ParseTimestamp(ArgumentResult result)
    {
        if (TimestampParser.TryParse(result.Tokens.Single().Value, out var timestamp, out var errorMessage))
        {
            return timestamp;
        }
        else
        {
            result.AddError(string.Join(" ", "Invalid timestamp.", errorMessage));
            return DateTimeOffset.UtcNow;
        }
    }
}
