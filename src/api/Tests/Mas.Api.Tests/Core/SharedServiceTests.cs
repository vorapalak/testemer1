using Mas.Api.Core.Implementation;

namespace Mas.Api.Tests.Core
{
    public class SharedServiceTests
    {
        [Fact]
        public void HashString_ReturnsConsistentHash_ForSameInput()
        {
            // Arrange
            var input = "testpassword";

            // Act
            var hash1 = SharedService.HashString(input);
            var hash2 = SharedService.HashString(input);

            // Assert
            Assert.Equal(hash1, hash2);
            Assert.False(string.IsNullOrWhiteSpace(hash1));
        }

        [Fact]
        public void HashString_ReturnsDifferentHash_ForDifferentInput()
        {
            // Arrange
            var input1 = "password1";
            var input2 = "password2";

            // Act
            var hash1 = SharedService.HashString(input1);
            var hash2 = SharedService.HashString(input2);

            // Assert
            Assert.NotEqual(hash1, hash2);
        }

        [Fact]
        public void HashString_HashIsSHA256Hex()
        {
            // Arrange
            var input = "abc123";

            // Act
            var hash = SharedService.HashString(input);

            // Assert
            // SHA256 hash is 64 hex characters
            Assert.Equal(64, hash.Length);
            // All characters should be hex digits
            foreach (char c in hash)
            {
                Assert.Contains(c, "0123456789abcdef");
            }
        }

        [Fact]
        public void HashString_EmptyString_ReturnsValidHash()
        {
            // Arrange
            var input = string.Empty;

            // Act
            var hash = SharedService.HashString(input);

            // Assert
            Assert.Equal(64, hash.Length);
            Assert.False(string.IsNullOrWhiteSpace(hash));
        }
    }
}
