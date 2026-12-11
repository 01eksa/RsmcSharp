using System.Reflection;
using System.Runtime.InteropServices;

namespace RsmcSharp;

internal static class NativeLoader
{
    public const string LibraryName = "rsmc";
    private static string? _customPath;
    private static bool _registered;

    private static readonly Lock NativeLoaderLock = new();

    internal static void SetLibraryPath(string path)
    {
        lock (NativeLoaderLock)
        {
            if (_registered)
            {
                throw new InvalidOperationException(
                    "Native library resolver is already registered; call SetLibraryPath before the first access to Rsmc");
            }

            ArgumentException.ThrowIfNullOrWhiteSpace(path);
            _customPath = path;
        }
    }

    internal static void EnsureRegistered()
    {
        lock (NativeLoaderLock)
        {
            if (_registered)
            {
                return;
            }

            NativeLibrary.SetDllImportResolver(typeof(NativeLoader).Assembly, Resolve);
            _registered = true;
        }
    }

    private static IntPtr Resolve(string libraryName, Assembly assembly, DllImportSearchPath? searchPath)
    {
        if (libraryName != LibraryName)
        {
            return IntPtr.Zero;
        }

        IntPtr handle;

        // Try load from custom path set from code
        if (!string.IsNullOrEmpty(_customPath) &&
            (NativeLibrary.TryLoad(_customPath, out handle) ||
             NativeLibrary.TryLoad(Path.Combine(_customPath, GetPlatformFileName()), out handle)))
        {
            return handle;
        }

        // Try load from custom path from environment variable
        var envPath = Environment.GetEnvironmentVariable("RSMC_NATIVE_LIB_PATH");
        if (!string.IsNullOrEmpty(envPath) &&
            (NativeLibrary.TryLoad(envPath, out handle) ||
             NativeLibrary.TryLoad(Path.Combine(envPath, GetPlatformFileName()), out handle)))
        {
            return handle;
        }

        // Try load using default dotnet mechanism
        if (NativeLibrary.TryLoad(LibraryName, assembly, searchPath, out handle))
        {
            return handle;
        }

        // Try load explicitly from the runtimes folder
        foreach (var candidate in GetFallbackCandidates())
        {
            if (File.Exists(candidate) && NativeLibrary.TryLoad(candidate, out handle))
            {
                return handle;
            }
        }

        return IntPtr.Zero;
    }

    private static IEnumerable<string> GetFallbackCandidates()
    {
        var rid = GetRid();
        var fileName = GetPlatformFileName();

        yield return Path.Combine(AppContext.BaseDirectory, "runtimes", rid, "native", fileName);

        var asmDir = Path.GetDirectoryName(typeof(NativeLoader).Assembly.Location);
        if (asmDir is not null)
        {
            yield return Path.Combine(asmDir, "runtimes", rid, "native", fileName);
        }
    }

    private static string GetRid()
    {
        var arch = RuntimeInformation.ProcessArchitecture switch
        {
            Architecture.X64 => "x64",
            Architecture.Arm64 => "arm64",
            var other => throw new PlatformNotSupportedException($"Unsupported architecture: {other}")
        };

        if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
        {
            return $"win-{arch}";
        }

        if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
        {
            return $"osx-{arch}";
        }

        if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
        {
            return $"linux-{arch}";
        }

        // For now, only Windows, macOS and Linux are supported
        throw new PlatformNotSupportedException("Unsupported OS platform.");
    }

    private static string GetPlatformFileName()
    {
        if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
        {
            return $"{LibraryName}.dll";
        }

        if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
        {
            return $"lib{LibraryName}.dylib";
        }

        if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
        {
            return $"lib{LibraryName}.so";
        }

        throw new PlatformNotSupportedException("Unsupported OS platform.");
    }
}

/// <summary>
/// Configures how the native <c>rsmc</c> library is located and loaded.
/// </summary>
/// <remarks>
/// Settings must be applied before the first access to <see cref="Rsmc"/>, because the library is resolved once, on first use.
/// <para>
/// The library is searched in the following order:
/// the path set by <see cref="SetLibraryPath"/>; the path from the <c>RSMC_NATIVE_LIB_PATH</c> environment variable;
/// the default system probing; and finally the regular binaries in <c>runtimes/{rid}/native</c>.
/// </para>
/// </remarks>
public static class RsmcNative
{
    /// <summary>
    /// Sets a custom path to the native rsmc library. This path has the highest priority.
    /// </summary>
    /// <remarks>
    /// If the library is not found at the provided path, the loader continues searching in other locations instead of throwing an error.
    /// </remarks>
    /// <param name="path">
    /// Path to the library file, or to a directory that contains it
    /// (the platform-specific file name is appended automatically).
    /// </param>
    /// <exception cref="InvalidOperationException">Library is already loaded.</exception>
    /// <exception cref="ArgumentException">Path is null or empty.</exception>
    public static void SetLibraryPath(string path)
    {
        NativeLoader.SetLibraryPath(path);
    }
}
