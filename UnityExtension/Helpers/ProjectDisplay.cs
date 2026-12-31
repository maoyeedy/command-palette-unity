using System;

namespace UnityExtension;

/// <summary>Formats Hub values with the names used by Unity Hub.</summary>
internal static class ProjectDisplay
{
    public static string EditorVersion(string version) =>
        string.IsNullOrWhiteSpace(version)
        || string.Equals(version, "Unknown", StringComparison.OrdinalIgnoreCase)
            ? "Editor version unknown"
            : $"Unity {version}";

    public static string RenderPipeline(string pipeline) =>
        pipeline.Trim().ToUpperInvariant() switch
        {
            "" or "UNKNOWN" => string.Empty,
            "BUILT_IN" or "BUILTIN" => "Built-in",
            _ => pipeline,
        };

    public static string TargetPlatform(string target) =>
        target.Trim().ToLowerInvariant() switch
        {
            "standalonewindows64" => "Windows 64-bit",
            "standalonewindows" => "Windows (32-bit)",
            "standaloneosx" => "macOS",
            "standalonelinux64" => "Linux",
            "embeddedlinux" => "Embedded Linux",
            "iphone" or "ios" => "iOS",
            "visionos" => "visionOS",
            "webgl" => "Web",
            "wsaplayer" => "Universal Windows Platform",
            "gamecorexboxseries" => "Game Core - Xbox Series",
            "gamecorexboxone" => "Game Core - Xbox One",
            "switch2" => "Switch 2",
            _ => target,
        };
}
