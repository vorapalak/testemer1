using Mas.Fx.Core.Services;

namespace Mas.Fx.Core.Tests;

public class SecretsServiceEnvVarsTests
{
    [Fact]
    public void SimpleTest()
    {
        Environment.SetEnvironmentVariable("MAS_DummySecret", "my_value");

        var sh = new AzureApiServiceLocalJsonFiles();
        var secret = sh.GetSecret("DummySecret");
        Assert.NotNull(secret);
        Assert.Equal("my_value", secret);
    }
}
