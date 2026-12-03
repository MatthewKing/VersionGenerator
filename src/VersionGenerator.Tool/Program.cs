using System.CommandLine;
using VersionGenerator.Tool;

var majorOption = Options.MajorVersion();
var minorOption = Options.MinorVersion();
var epochOption = Options.Epoch();
var timestampOption = Options.Timestamp();

var root = new RootCommand("Version Generator");
root.Subcommands.Add(Commands.A(majorOption, minorOption, timestampOption));
root.Subcommands.Add(Commands.B(timestampOption));
root.Subcommands.Add(Commands.C(majorOption, timestampOption));
root.Subcommands.Add(Commands.D(majorOption, timestampOption));
root.Subcommands.Add(Commands.E(majorOption, epochOption, timestampOption));

return await root.Parse(args).InvokeAsync();
