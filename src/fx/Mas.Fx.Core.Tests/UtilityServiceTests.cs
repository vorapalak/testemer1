using Mas.Fx.Core.Services;

namespace Mas.Fx.Core.Tests;

public class UtilityServiceTests
{
    [Fact]
    public void NormalizeVersionTest()
    {
        var us = new UtilityService();
        var shortStringVersion = new Version("1.0");
        var shortConstructedVersion = new Version(1, 0, 0);

        Assert.NotEqual(shortStringVersion, shortConstructedVersion);
        Assert.Equal(us.NormalizeVersion(shortStringVersion), us.NormalizeVersion(shortConstructedVersion));
    }
}
