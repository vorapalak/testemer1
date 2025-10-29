using Mas.Common.Core.Extensions;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Mas.Common.Tests.Extensions
{
    public class JsonExtensionsTests
    {
        [Fact]
        public void Deserialize_ValidJson_ReturnsObject()
        {
            var json = "{\"Name\":\"Test\",\"Value\":123}";
            var result = json.Deserialize<JsonMockTestClass>();
            Assert.NotNull(result);
            Assert.Equal("Test", result!.Name);
            Assert.Equal(123, result.Value);
        }

        [Fact]
        public void Deserialize_EmptyString_ReturnsDefault()
        {
            string json = "";
            var result = json.Deserialize<JsonMockTestClass>();
            Assert.Null(result);
        }

        [Fact]
        public void Deserialize_NullString_ReturnsDefault()
        {
            string? json = null;
            var result = json.Deserialize<JsonMockTestClass>();
            Assert.Null(result);
        }

        [Fact]
        public void SerializeObject_ValidJTokens_ReturnsTrimmedString()
        {
            var tokens = new List<JToken>
            {
                JToken.FromObject(new { Name = "A" }),
                JToken.FromObject(new { Name = "B" })
            };
            var delimiters = new[] { '[', ']' };
            var result = tokens.SerializeObject(Formatting.None, delimiters);
            Assert.DoesNotContain("[", result);
            Assert.DoesNotContain("]", result);
            Assert.Contains("Name", result);
        }

        [Fact]
        public void SerializeObject_NullDelimiters_ReturnsEmptyString()
        {
            var tokens = new List<JToken> { JToken.FromObject(new { }) };
            var result = tokens.SerializeObject(Formatting.None, null!);
            Assert.Equal(string.Empty, result);
        }

        [Fact]
        public void SerializeObject_EmptyDelimiters_ReturnsEmptyString()
        {
            var tokens = new List<JToken> { JToken.FromObject(new { }) };
            var result = tokens.SerializeObject(Formatting.None, new char[0]);
            Assert.Equal(string.Empty, result);
        }

        [Fact]
        public void IsNullOrEmpty_JToken_Null_ReturnsTrue()
        {
            JToken? token = null;
            Assert.True(JsonExtensions.IsNullOrEmpty(token));
        }

        [Fact]
        public void IsNullOrEmpty_JToken_EmptyArray_ReturnsTrue()
        {
            var token = new JArray();
            Assert.True(token.IsNullOrEmpty());
        }

        [Fact]
        public void IsNullOrEmpty_JToken_EmptyObject_ReturnsTrue()
        {
            var token = new JObject();
            Assert.True(token.IsNullOrEmpty());
        }

        [Fact]
        public void IsNullOrEmpty_JToken_EmptyString_ReturnsTrue()
        {
            var token = JToken.FromObject("");
            Assert.True(token.IsNullOrEmpty());
        }

        [Fact]
        public void IsNullOrEmpty_JToken_NonEmptyString_ReturnsFalse()
        {
            var token = JToken.FromObject("abc");
            Assert.False(token.IsNullOrEmpty());
        }

        [Fact]
        public void IsNullOrEmpty_JObject_Null_ReturnsTrue()
        {
            JObject? obj = null;
            Assert.True(JsonExtensions.IsNullOrEmpty(obj));
        }

        [Fact]
        public void IsNullOrEmpty_JObject_Empty_ReturnsTrue()
        {
            var obj = new JObject();
            Assert.True(obj.IsNullOrEmpty());
        }

        [Fact]
        public void IsNullOrEmpty_JObject_WithValues_ReturnsFalse()
        {
            var obj = JObject.FromObject(new { Name = "Test" });
            Assert.False(obj.IsNullOrEmpty());
        }

        private class JsonMockTestClass
        {
            public string? Name { get; set; }
            public int Value { get; set; }
        }
    }
}
