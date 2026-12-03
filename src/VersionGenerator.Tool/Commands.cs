using System;
using System.CommandLine;

namespace VersionGenerator.Tool;

public static class Commands
{
    public static Command A(Option<int> majorOption, Option<int> minorOption, Option<DateTimeOffset> timestampOption)
    {
        var command = new Command("A", "Generates a version using the type-A format") { majorOption, minorOption, timestampOption };
        command.SetAction(parseResult =>
        {
            var major = parseResult.GetValue(majorOption);
            var minor = parseResult.GetValue(minorOption);
            var timestamp = parseResult.GetTimestampOrNow(timestampOption);
            var version = VersionTypeA.GenerateFromTimestamp(timestamp, major, minor);
            Console.WriteLine(version);
        });

        return command;
    }

    public static Command B(Option<DateTimeOffset> timestampOption)
    {
        var command = new Command("B", "Generates a version using the type-B format") { timestampOption };
        command.SetAction(parseResult =>
        {
            var timestamp = parseResult.GetTimestampOrNow(timestampOption);
            var version = VersionTypeB.GenerateFromTimestamp(timestamp);
            Console.WriteLine(version);
        });

        return command;
    }

    public static Command C(Option<int> majorOption, Option<DateTimeOffset> timestampOption)
    {
        var command = new Command("C", "Generates a version using the type-C format") { majorOption, timestampOption };
        command.SetAction(parseResult =>
        {
            var major = parseResult.GetValue(majorOption);
            var timestamp = parseResult.GetTimestampOrNow(timestampOption);
            var version = VersionTypeC.GenerateFromTimestamp(timestamp, major);
            Console.WriteLine(version);
        });

        return command;
    }

    public static Command D(Option<int> majorOption, Option<DateTimeOffset> timestampOption)
    {
        var command = new Command("D", "Generates a version using the type-D format") { majorOption, timestampOption };
        command.SetAction(parseResult =>
        {
            var major = parseResult.GetValue(majorOption);
            var timestamp = parseResult.GetTimestampOrNow(timestampOption);
            var version = VersionTypeD.GenerateFromTimestamp(timestamp, major);
            Console.WriteLine(version);
        });

        return command;
    }

    public static Command E(Option<int> majorOption, Option<DateTimeOffset> epochOption, Option<DateTimeOffset> timestampOption)
    {
        var command = new Command("E", "Generates a version using the type-E format") { majorOption, epochOption, timestampOption };
        command.SetAction(parseResult =>
        {
            var major = parseResult.GetValue(majorOption);
            var epoch = parseResult.GetValue(epochOption);
            var timestamp = parseResult.GetTimestampOrNow(timestampOption);

            if (timestamp < epoch)
            {
                Console.Error.WriteLine("The epoch must not be later than the timestamp.");
                return 1;
            }

            if (timestamp - epoch > VersionTypeE.MaximumTimeSinceEpoch)
            {
                Console.Error.WriteLine("The epoch is too far before the timestamp. A type-E version can only represent just under 16 years past its epoch.");
                return 1;
            }

            var version = VersionTypeE.GenerateFromTimestamp(timestamp, major, epoch);
            Console.WriteLine(version);
            return 0;
        });

        return command;
    }
}
