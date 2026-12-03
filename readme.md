VersionGenerator
================

A simple library and associated [dotnet tool](https://docs.microsoft.com/en-us/dotnet/core/tools/global-tools) that can be used to automatically generate version numbers in a variety of formats.

What version formats can it produce?
------------------------------------

This project is still a work in progress, so there are only five formats available at the moment.

In addition, I haven't come up with names for them yet, so they are currently just called `A`, `B`, `C`, `D`, and `E`.

**Type A**: This is the same algorithm as Microsoft's automatic assembly versioning in .NET (you know, the one you get when you use a wildcard in your AssemblyVersionAttribute... `[AssemblyVersion("1.0.*")]`).

**Type B**: This is a MSI-friendly way of encoding the current date into a version, with all the restrictions that Windows Installer places on version numbers. I'll write more on this method later.

**Type C**: This is another take on the algorithm above. It has a lower resolution, but allows you to set the major version. I'll write more on this method later.

**Type D**: This is very similar to type C, but uses 10-minute increments instead of 60-minute increments.

**Type E**: This encodes the time elapsed since an epoch that you choose, in 30-second increments, spread across the minor and build parts. It also allows you to set the major version. A single epoch can cover just under 16 years, and the intention is that you bump the epoch each time you bump the major version.

Quickstart
----------

VersionGenerator is available both as a dotnet tool, and as a standard library.

### Using the tool:

1) Install the tool:

```
dotnet tool install -g VersionGenerator.Tool
```

2) Run the tool:

```
vgen A --timestamp now --major 1 --minor 0
```

Run `vgen --help` (or `vgen <type> --help`) to see all of the available options.

### Using the library.

1) Install the NuGet package:

```
PM> Install-Package VersionGenerator
```

or

```
dotnet add package VersionGenerator
```

2) Call the relevant API:

```csharp
var version = VersionTypeA.GenerateFromTimestamp(timestamp: DateTimeOffset.Now, major: 1, minor: 0);
```

License and copyright
---------------------

Copyright Matthew King.
Distributed under the [MIT License](http://opensource.org/licenses/MIT).
Refer to license.txt for more information.
