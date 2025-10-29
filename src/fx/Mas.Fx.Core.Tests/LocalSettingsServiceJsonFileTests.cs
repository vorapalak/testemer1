using Mas.Fx.Core.Services;

namespace Mas.Fx.Core.Tests
{

    public sealed class LocalSettingsServiceJsonFileTests
    {
        [Fact]
        public void GetSettingTest()
        {
            var lsh = new LocalSettingsServiceJsonFile();
            var v = lsh.GetSetting("TestSetting");
            Assert.Equal("Hi!", v);
        }

        [Fact]
        public void GetSettingAsBoolTest()
        {
            var lsh = new LocalSettingsServiceJsonFile();
            var v = lsh.GetSettingAsBool("TestBoolSetting");
            Assert.True(v);
        }

        [Fact]
        public void GetSettingAsBoolInvalidTest()
        {
            var ex = Assert.Throws<ArgumentNullException>(() =>
            {
                var lsh = new LocalSettingsServiceJsonFile();
                var v = lsh.GetSettingAsBool("InvalidTestBoolSetting");
            });

            Assert.Contains("cannot be parsed as a boolean value", ex.Message);
        }

        [Fact]
        public void MissingRequiredSettingTest()
        {
            var ex = Assert.Throws<ArgumentNullException>(() =>
            {
                var lsh = new LocalSettingsServiceJsonFile();
                var v = lsh.GetSettingAsBool("foobar");
            });

            Assert.Contains("is not defined", ex.Message);
        }

        [Fact]
        public void GetOptionalMissingSettingTest()
        {
            var lsh = new LocalSettingsServiceJsonFile();
            var v = lsh.GetSetting("foobar", isRequired: false);
            Assert.Null(v);
        }
    }
}
