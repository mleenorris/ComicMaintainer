using System.Xml.Linq;

namespace ComicMaintainer.Tests.Security;

/// <summary>
/// Packages the image scan flagged, which must stay at or above the release that fixes them.
/// </summary>
public sealed class PatchedPackageVersionTests
{
    private static string RepositoryRoot
    {
        get
        {
            var current = new DirectoryInfo(AppContext.BaseDirectory);
            while (current is not null && !File.Exists(Path.Join(current.FullName, "ComicMaintainer.sln")))
            {
                current = current.Parent;
            }

            return Assert.IsType<DirectoryInfo>(current).FullName;
        }
    }

    private static Version ReferencedVersion(string package)
    {
        var project = Path.Join(RepositoryRoot, "src", "ComicMaintainer.Core", "ComicMaintainer.Core.csproj");
        var reference = XDocument.Load(project)
            .Descendants("PackageReference")
            .SingleOrDefault(r => (string?)r.Attribute("Include") == package);

        Assert.NotNull(reference);
        return Version.Parse((string)reference.Attribute("Version")!);
    }

    // CVE-2026-136581 (fixed in 11.0.1)
    [Fact]
    public void IdentityEntityFrameworkCore_IsAtLeast_11_0_1() =>
        Assert.True(ReferencedVersion("Microsoft.AspNetCore.Identity.EntityFrameworkCore") >= new Version(11, 0, 1));

    // CVE-2026-128145 (fixed in 11.0.1); otherwise resolved transitively at 10.0.2.
    [Fact]
    public void BclCryptography_IsPinnedAtLeast_11_0_1() =>
        Assert.True(ReferencedVersion("Microsoft.Bcl.Cryptography") >= new Version(11, 0, 1));
}
