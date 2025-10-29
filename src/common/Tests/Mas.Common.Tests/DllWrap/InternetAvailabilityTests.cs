using Mas.Common.DllWrap.Implementation;

namespace Mas.Common.DllWarp.Tests;
public class InternetAvailabilityTests
{
    [Fact]
    public void IsInternetAvailable_ReturnsBool()
    {
        // Act
        bool result = InternetAvailability.IsInternetAvailable();

        // Assert
        Assert.IsType<bool>(result);
    }
}
