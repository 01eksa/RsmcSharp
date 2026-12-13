# RsmcSharp

C# wrapper over [rsmc](https://github.com/01eksa/rsmc) — a fast and simple **stateless Reversi/Othello model**.

## Requirements

- .NET 10 or later.
- rsmc v1.x.x

The package ships with rsmc builds for win-x64, win-arm64, linux-x64, linux-arm64, osx-x64, osx-arm64.
If you need to run it on other platforms, you can build rsmc from source and then set the path before first use of Rsmc

In code:

```csharp
RsmcNative.SetLibraryPath("/path/to/librsmc.so");
```

Or set the environment variable:

```shell
RSMC_NATIVE_LIB_PATH='/path/to/librsmc.so'
```

## Install

```shell
dotnet add package RsmcSharp --prerelease
```

Current version is pre-release. The 1.x API is stable — the beta suffix marks that user-facing
documentation has not been published yet, not that the API may change.

## Examples

See [examples/ReversiCLI](https://github.com/01eksa/RsmcSharp/tree/main/examples/ReversiCLI).
