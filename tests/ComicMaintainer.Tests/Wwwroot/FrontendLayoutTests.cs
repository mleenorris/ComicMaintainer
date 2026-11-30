using System.Text.RegularExpressions;
using ComicMaintainer.Core.Services;

namespace ComicMaintainer.Tests.Wwwroot;

/// <summary>
/// Layout contracts of <c>css/main.css</c> that a text check can hold: the test harness loads no stylesheets, and
/// jsdom lays nothing out.
/// </summary>
public class FrontendLayoutTests
{
    [Fact]
    public void OverviewRowCards_AreAlwaysRendered()
    {
        // The overview's rows scroll sideways, so most of their cards are off screen. Skipped by
        // content-visibility: auto, a card kept .series-card's 300px height estimate, and a row is as tall as its
        // tallest card: on a phone (198px tall cards) each row stood about 100px too tall until scrolled through.
        var css = WwwrootFiles.Read("css/main.css").Replace("\r\n", "\n");
        var rule = Regex.Match(css, @"(?m)^\.overview-carousel \.series-card \{(?<body>[^}]*)\}");

        Assert.True(rule.Success, "css/main.css has no rule for .overview-carousel .series-card");
        Assert.Matches(@"content-visibility:\s*visible;", rule.Groups["body"].Value);
        Assert.Matches(@"contain-intrinsic-block-size:\s*none;", rule.Groups["body"].Value);
        // Rendering every card of a row stays cheap only while rows are short.
        Assert.InRange(OverviewService.RowCap, 1, 50);
    }
}
