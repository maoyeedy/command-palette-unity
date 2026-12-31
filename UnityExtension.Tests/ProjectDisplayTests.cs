using System;
using System.Linq;
using Xunit;

namespace UnityExtension.Tests;

public sealed class ProjectDisplayTests
{
    private static readonly string[] ProjectDetailKeys =
    [
        "Last modified",
        "Path",
        "Tags",
        "Render pipeline",
        "Target platform",
    ];

    [Theory]
    [InlineData("6000.3.27f1", "Unity 6000.3.27f1")]
    [InlineData("Unknown", "Editor version unknown")]
    [InlineData("", "Editor version unknown")]
    [InlineData("  ", "Editor version unknown")]
    public void Editor_version_is_explicit(string version, string expected)
    {
        Assert.Equal(expected, ProjectDisplay.EditorVersion(version));
    }

    [Theory]
    [InlineData("BUILT_IN", "Built-in")]
    [InlineData("builtin", "Built-in")]
    [InlineData("URP", "URP")]
    [InlineData("HDRP", "HDRP")]
    [InlineData("UNKNOWN", "")]
    public void Render_pipeline_uses_hub_names(string pipeline, string expected)
    {
        Assert.Equal(expected, ProjectDisplay.RenderPipeline(pipeline));
    }

    [Theory]
    [InlineData("StandaloneWindows64", "Windows 64-bit")]
    [InlineData("StandaloneWindows", "Windows (32-bit)")]
    [InlineData("StandaloneOSX", "macOS")]
    [InlineData("StandaloneLinux64", "Linux")]
    [InlineData("EmbeddedLinux", "Embedded Linux")]
    [InlineData("iPhone", "iOS")]
    [InlineData("iOS", "iOS")]
    [InlineData("visionOS", "visionOS")]
    [InlineData("WebGL", "Web")]
    [InlineData("WSAPlayer", "Universal Windows Platform")]
    [InlineData("GameCoreXboxSeries", "Game Core - Xbox Series")]
    [InlineData("GameCoreXboxOne", "Game Core - Xbox One")]
    [InlineData("Switch2", "Switch 2")]
    [InlineData("Android", "Android")]
    public void Target_platform_uses_hub_names(string target, string expected)
    {
        Assert.Equal(expected, ProjectDisplay.TargetPlatform(target));
    }

    [Fact]
    public void Details_do_not_repeat_the_editor_version()
    {
        var project = new UnityProject
        {
            Title = "Game",
            Path = @"C:\Projects\Game",
            Version = "6000.3.27f1",
            LastModified = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(),
            Exists = true,
            Tags = new[] { "mobile" },
            RenderPipeline = "BUILT_IN",
            BuildTarget = "StandaloneWindows64",
        };

        var details = UnityExtensionPage.BuildDetails(project);

        Assert.Equal(ProjectDetailKeys, details.Metadata.Select(element => element.Key));
        Assert.Empty(details.Body);
    }

    [Fact]
    public void Details_omit_unknown_values()
    {
        var project = new UnityProject { Path = @"C:\Gone", RenderPipeline = "UNKNOWN" };

        Assert.Equal(
            "Path",
            Assert.Single(UnityExtensionPage.BuildDetails(project).Metadata).Key
        );
    }

    [Theory]
    [InlineData(1, 1, "No matching Unity projects", "Try a different search.")]
    [InlineData(
        0,
        0,
        "No Unity projects found",
        "Add or open a project in Unity Hub to see it here."
    )]
    [InlineData(
        0,
        2,
        "All Unity projects are missing",
        "Turn off \"Hide missing projects\" in extension settings to show them."
    )]
    public void Empty_content_distinguishes_search_hidden_and_no_projects(
        int visibleProjectCount,
        int totalProjectCount,
        string expectedTitle,
        string expectedSubtitle
    )
    {
        var content = UnityExtensionPage.CreateEmptyContent(visibleProjectCount, totalProjectCount);

        Assert.Equal(expectedTitle, content.Title);
        Assert.Equal(expectedSubtitle, content.Subtitle);
    }
}
