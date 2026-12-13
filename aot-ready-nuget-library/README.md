# AOT-ready NuGet library

`Codebytes.JsonFeed` is a small multi-targeted NuGet library that is trim- and
Native AOT-compatible. A test app proves it by publishing with `PublishAot`
against the packed package.

Companion to the post *Building an AOT-ready NuGet library in C# 15* on
[chris-ayers.com](https://chris-ayers.com/posts/aot-ready-nuget-library/).

## Prerequisites

- .NET 11 SDK (11.0.101 or later).
- For the Native AOT publish on Windows: Visual Studio with the Desktop development with C++ workload.

Nothing is pushed anywhere. Packages go to a local folder feed under
`artifacts/`, and restored packages go to `.packages/`.

## Layout

| Path | What it is |
| --- | --- |
| `src/Codebytes.JsonFeed/` | The library: source-generated JSON and an annotated reflection overload |
| `test/AotSmoke/` | Console app that references the packed package and publishes with `PublishAot` |
| `attempts/` | The reflection-based first cut (0.9.0) and an app that consumes it |
| `csharp15-features/` | One file per C# 15 feature, compiled against all three targets |

## Run it

From this folder, pack the library, then publish the test app:

```bash
dotnet pack src/Codebytes.JsonFeed -c Release -o artifacts/packages
dotnet publish test/AotSmoke -c Release -f net11.0
```

The executable is under `test/AotSmoke/bin/Release/net11.0/<rid>/publish/`. It
publishes with no warnings and prints the feed title and one item.

If you repack the same version, delete `.packages/codebytes.jsonfeed` first, or
NuGet restores the cached copy.

## The failing first cut

```bash
dotnet pack attempts/v1-reflection -c Release -o artifacts/attempts
dotnet publish attempts/smoke-v1 -c Release
```

Publish reports `IL2104` and `IL3053`, and the executable throws
`InvalidOperationException` on its first call.

## C# 15 feature check

Pick a file from `csharp15-features/features/` with the `Feature` property:

```bash
dotnet build csharp15-features -p:Feature=staticiface
dotnet build csharp15-features -p:Feature=union
```

| Feature file | `netstandard2.0` | `net10.0` | `net11.0` |
| --- | --- | --- | --- |
| `staticiface`, `collargs`, `extindexer`, `labeled` | Builds | Builds | Builds |
| `union`, `closed` | Fails | Fails | Builds |
| `dim`, `staticabstract` | Fails | Builds | Builds |
