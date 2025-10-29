using Mas.Common.Database.Extensions;
using Mas.Common.Database.Model;
using Mas.Common.Tests.Database.Shared;
using Moq;
using MySqlConnector;
using Oracle.ManagedDataAccess.Client;
using System.Data;
using System.Reflection;

namespace Mas.Common.Tests.Extensions
{
    public class DbExtensionsTests
    {
        private class TestEntity
        {
            public int Id { get; set; }
            public string Name { get; set; }
        }

        [Fact]
        public void MapParametersToCollection_MySqlDbParameter_NullParameters_ThrowsArgumentNullException()
        {
            // Arrange
            IDataParameterCollection collection = new FakeDbParameterCollection();

            // Act & Assert
            Assert.Throws<ArgumentNullException>(() =>
                collection.MapParametersToCollection((IEnumerable<MySqlDbParameter>)null));
        }

        [Fact]
        public void MapParametersToCollection_OracleDbParameter_NullParameters_ThrowsArgumentNullException()
        {
            // Arrange
            IDataParameterCollection collection = new FakeDbParameterCollection();

            // Act & Assert
            Assert.Throws<ArgumentNullException>(() =>
                collection.MapParametersToCollection((IEnumerable<OracleDbParameter>)null));
        }

        [Fact]
        public void MapToList_BasicType_ReturnsList()
        {
            var mockReader = new Mock<IDataReader>();
            mockReader.Setup(r => r.FieldCount).Returns(1);
            mockReader.Setup(r => r.GetName(0)).Returns("Id");

            var callCount = 0;
            mockReader.Setup(r => r.Read()).Returns(() => callCount++ < 2);
            mockReader.SetupSequence(r => r.GetValue(0))
                .Returns(1)
                .Returns(2);
            mockReader.Setup(r => r.IsDBNull(0)).Returns(false);

            var result = mockReader.Object.MapToList<int>().ToList();

            Assert.Equal(2, result.Count);
            Assert.Contains(1, result);
            Assert.Contains(2, result);
        }

        [Fact]
        public void MapToList_ComplexType_ReturnsList()
        {
            var mockReader = new Mock<IDataReader>();
            mockReader.Setup(r => r.FieldCount).Returns(2);
            mockReader.Setup(r => r.GetName(0)).Returns("Id");
            mockReader.Setup(r => r.GetName(1)).Returns("Name");

            var data = new List<(int, string)>
            {
                (1, "Alice"),
                (2, "Bob")
            };
            var index = -1;
            mockReader.Setup(r => r.Read()).Returns(() =>
            {
                index++;
                return index < data.Count;
            });
            mockReader.Setup(r => r.GetOrdinal("Id")).Returns(0);
            mockReader.Setup(r => r.GetOrdinal("Name")).Returns(1);
            mockReader.Setup(r => r.IsDBNull(It.IsAny<int>())).Returns(false);
            mockReader.Setup(r => r.GetValue(0)).Returns(() => data[index].Item1);
            mockReader.Setup(r => r.GetValue(1)).Returns(() => data[index].Item2);

            var result = mockReader.Object.MapToList<TestEntity>().ToList();

            Assert.Equal(2, result.Count);
            Assert.Equal(1, result[0].Id);
            Assert.Equal("Alice", result[0].Name);
            Assert.Equal(2, result[1].Id);
            Assert.Equal("Bob", result[1].Name);
        }

        [Fact]
        public void Map_NullableType_ReturnsValue()
        {
            object value = 42;
            var result = value.Map<int>();
            Assert.Equal(42, result);
        }

        [Fact]
        public void MapParametersToCollection_MySqlParameters_AddsParameters()
        {
            var parameters = new List<MySqlDbParameter>
            {
                new MySqlDbParameter { Name = "@id", Type = MySqlDbType.Int32, Value = 1, Direction = ParameterDirection.Input, Size = 5 }
            };
            var mockCollection = new Mock<IDataParameterCollection>();
            mockCollection.Setup(c => c.Add(It.IsAny<object>())).Verifiable();

            mockCollection.Object.MapParametersToCollection(parameters);

            mockCollection.Verify(c => c.Add(It.IsAny<object>()), Times.Once);
        }

        [Fact]
        public void MapParametersToCollection_OracleParameters_AddsParameters()
        {
            var parameters = new List<OracleDbParameter>
            {
                new OracleDbParameter { Name = ":id", Type = OracleDbType.Int32, Value = 1, Direction = ParameterDirection.Input, Size = 4 }
            };
            var mockCollection = new Mock<IDataParameterCollection>();
            mockCollection.Setup(c => c.Add(It.IsAny<object>())).Verifiable();

            mockCollection.Object.MapParametersToCollection(parameters);

            mockCollection.Verify(c => c.Add(It.IsAny<object>()), Times.Once);
        }


        [CLSCompliant(false)]
        [Theory]
        [InlineData(typeof(int), true)] // IsPrimitive
        [InlineData(typeof(string), true)] // TypeCode.String
        [InlineData(typeof(DateTime), true)] // TypeCode.DateTime
        [InlineData(typeof(Guid), true)] // TypeCode.Object when type == typeof(Guid)
        [InlineData(typeof(decimal), true)] // TypeCode.Decimal
        [InlineData(typeof(object), false)] // TypeCode.Object, not Guid
        [InlineData(typeof(double), true)] // IsPrimitive
        [InlineData(typeof(byte), true)] // IsPrimitive
        [InlineData(typeof(float), true)] // IsPrimitive
        [InlineData(typeof(bool), true)] // IsPrimitive
        [InlineData(typeof(char), true)] // IsPrimitive
        [InlineData(typeof(long), true)] // IsPrimitive
        [InlineData(typeof(short), true)] // IsPrimitive
        [InlineData(typeof(uint), true)] // IsPrimitive
        [InlineData(typeof(ulong), true)] // IsPrimitive
        [InlineData(typeof(ushort), true)] // IsPrimitive
        [InlineData(typeof(sbyte), true)] // IsPrimitive
        [InlineData(typeof(System.Collections.Generic.List<int>), false)] // Not basic
        public void IsBasicType_CoversAllCases(Type type, bool expected)
        {
            // Arrange
            var method = typeof(DbExtensions).GetMethod("IsBasicType", BindingFlags.NonPublic | BindingFlags.Static);
            Assert.NotNull(method);

            // Act
            var result = method.Invoke(null, new object[] { type });

            // Assert
            Assert.Equal(expected, result);
        }
    }
}
