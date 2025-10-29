using Mas.Common.Core.Extensions;
using Xunit;
using Newtonsoft.Json;

namespace Mas.Common.Tests.Extensions
{
    public class ObjectToFileExtensionsTests
    {
        private sealed class Sample
        {
            public int Id { get; set; }
            public string? Name { get; set; }
            public string? Optional { get; set; }
        }

        [Fact]
        public void SaveToFile_WritesJson_AndCreatesDirectory()
        {
            // Arrange
            var tempRoot = Path.Combine(Path.GetTempPath(), "MasTests", Guid.NewGuid().ToString("N"));
            var filePath = Path.Combine(tempRoot, "sample.json");
            var obj = new Sample { Id = 7, Name = "test" };

            try
            {
                // Act
                obj.SaveToFile(filePath);

                // Assert
                Assert.True(File.Exists(filePath));
                var content = File.ReadAllText(filePath);
                Assert.Contains("\"Id\":", content);
                Assert.Contains("\"Name\":", content);
                Assert.Contains("test", content);
                Assert.True(Directory.Exists(tempRoot));
            }
            finally
            {
                if (Directory.Exists(tempRoot))
                {
                    Directory.Delete(tempRoot, recursive: true);
                }
            }
        }

        [Fact]
        public void SaveToFile_Throws_WhenOverwriteIsFalse_AndFileExists()
        {
            // Arrange
            var tempRoot = Path.Combine(Path.GetTempPath(), "MasTests", Guid.NewGuid().ToString("N"));
            var filePath = Path.Combine(tempRoot, "exists.json");
            var obj = new Sample { Id = 1, Name = "a" };

            Directory.CreateDirectory(tempRoot);
            File.WriteAllText(filePath, "{}");

            try
            {
                // Act + Assert
                Assert.Throws<IOException>(() => obj.SaveToFile(filePath, overwrite: false));
            }
            finally
            {
                if (Directory.Exists(tempRoot))
                {
                    Directory.Delete(tempRoot, recursive: true);
                }
            }
        }

        [Fact]
        public void SaveToFile_Throws_OnNullObject()
        {
            // Arrange
            object? obj = null;
            var filePath = Path.Combine(Path.GetTempPath(), "MasTests", Guid.NewGuid().ToString("N"), "null.json");

            // Act + Assert
            Assert.Throws<ArgumentNullException>(() => ObjectToFileExtensions.SaveToFile<object?>(obj, filePath));
        }

        [Theory]
        [InlineData("")]
        [InlineData(" ")]
        [InlineData("\t")]
        public void SaveToFile_Throws_OnEmptyPath(string path)
        {
            var obj = new Sample { Id = 2, Name = "b" };
            Assert.Throws<ArgumentException>(() => obj.SaveToFile(path));
        }

        [Fact]
        public void SaveToFile_WritesUtf8_WithoutBom()
        {
            // Arrange
            var tempRoot = Path.Combine(Path.GetTempPath(), "MasTests", Guid.NewGuid().ToString("N"));
            var filePath = Path.Combine(tempRoot, "nobom.json");
            var obj = new Sample { Id = 3, Name = "c" };

            try
            {
                // Act
                obj.SaveToFile(filePath);

                // Assert
                using var fs = new FileStream(filePath, FileMode.Open, FileAccess.Read);
                Span<byte> buffer = stackalloc byte[3];
                int read = fs.Read(buffer);
                // UTF-8 BOM: EF BB BF
                bool hasBom = read >= 3 && buffer[0] == 0xEF && buffer[1] == 0xBB && buffer[2] == 0xBF;
                Assert.False(hasBom);
            }
            finally
            {
                if (Directory.Exists(tempRoot))
                {
                    Directory.Delete(tempRoot, recursive: true);
                }
            }
        }

        // ---------------- string overload tests ----------------

        [Fact]
        public void SaveToFile_String_WritesText_AndCreatesDirectory()
        {
            var tempRoot = Path.Combine(Path.GetTempPath(), "MasTests", Guid.NewGuid().ToString("N"));
            var filePath = Path.Combine(tempRoot, "text.txt");
            var text = "hello world";

            try
            {
                text.SaveToFile(filePath);

                Assert.True(File.Exists(filePath));
                var content = File.ReadAllText(filePath);
                Assert.Equal(text, content);
            }
            finally
            {
                if (Directory.Exists(tempRoot))
                {
                    Directory.Delete(tempRoot, recursive: true);
                }
            }
        }

        [Fact]
        public void SaveToFile_String_Throws_WhenOverwriteIsFalse_AndFileExists()
        {
            var tempRoot = Path.Combine(Path.GetTempPath(), "MasTests", Guid.NewGuid().ToString("N"));
            var filePath = Path.Combine(tempRoot, "exists.txt");
            Directory.CreateDirectory(tempRoot);
            File.WriteAllText(filePath, "old");

            try
            {
                Assert.Throws<IOException>(() => "new".SaveToFile(filePath, overwrite: false));
            }
            finally
            {
                if (Directory.Exists(tempRoot))
                {
                    Directory.Delete(tempRoot, recursive: true);
                }
            }
        }

        [Fact]
        public void SaveToFile_String_Throws_OnNullString()
        {
            string? text = null;
            var filePath = Path.Combine(Path.GetTempPath(), "MasTests", Guid.NewGuid().ToString("N"), "null.txt");

            Assert.Throws<ArgumentNullException>(() => ObjectToFileExtensions.SaveToFile(text!, filePath));
        }

        [Theory]
        [InlineData("")]
        [InlineData(" ")]
        [InlineData("\t")]
        public void SaveToFile_String_Throws_OnEmptyPath(string path)
        {
            Assert.Throws<ArgumentException>(() => "data".SaveToFile(path));
        }       

        [Fact]
        public void SaveToFile_String_Throws_OnNullPath()
        {
            string? path = null;    
            Assert.Throws<ArgumentNullException>(() => "data".SaveToFile(path));
        }

        [Fact]
        public void SaveToFile_String_Overwrite_ReplacesContent()
        {
            var tempRoot = Path.Combine(Path.GetTempPath(), "MasTests", Guid.NewGuid().ToString("N"));
            var filePath = Path.Combine(tempRoot, "overwrite.txt");
            Directory.CreateDirectory(tempRoot);
            File.WriteAllText(filePath, "old");

            try
            {
                "new".SaveToFile(filePath, overwrite: true);
                var content = File.ReadAllText(filePath);
                Assert.Equal("new", content);
            }
            finally
            {
                if (Directory.Exists(tempRoot))
                {
                    Directory.Delete(tempRoot, recursive: true);
                }
            }
        }

        [Fact]
        public void SaveToFile_Object_Serializes_ToValidJson()
        {
            var tempRoot = Path.Combine(Path.GetTempPath(), "MasTests", Guid.NewGuid().ToString("N"));
            var filePath = Path.Combine(tempRoot, "object.json");
            var original = new Sample { Id = 42, Name = "answer", Optional = null };

            try
            {
                original.SaveToFile(filePath);
                var content = File.ReadAllText(filePath);
                var deserialized = JsonConvert.DeserializeObject<Sample>(content);
                Assert.NotNull(deserialized);
                Assert.Equal(original.Id, deserialized!.Id);
                Assert.Equal(original.Name, deserialized.Name);
                Assert.Null(deserialized.Optional);
            }
            finally
            {
                if (Directory.Exists(tempRoot))
                {
                    Directory.Delete(tempRoot, recursive: true);
                }
            }
        }
    }
}
