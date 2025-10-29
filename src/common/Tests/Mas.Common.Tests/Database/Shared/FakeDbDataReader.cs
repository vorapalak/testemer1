using Moq;
using System.Data.Common;
using System.Reflection;

namespace Mas.Common.Tests.Database.Shared
{
    internal static class FakeDbDataReader
    {
        public static Mock<DbDataReader> CreateMockReader<T>(IEnumerable<T> items)
        {
            var mockReader = new Mock<DbDataReader>();
            var properties = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance);

            var enumerator = items.GetEnumerator();
            mockReader.Setup(r => r.Read()).Returns(() => enumerator.MoveNext());

            mockReader.Setup(r => r.FieldCount).Returns(properties.Length);

            mockReader.Setup(r => r.GetName(It.IsAny<int>()))
                .Returns<int>(i => properties[i].Name);

            mockReader.Setup(r => r.GetOrdinal(It.IsAny<string>()))
                .Returns<string>(name =>
                    Array.FindIndex(properties, p => p.Name.Equals(name, StringComparison.OrdinalIgnoreCase)));

            mockReader.Setup(r => r.GetValue(It.IsAny<int>()))
                .Returns<int>(i =>
                {
                    var value = properties[i].GetValue(enumerator.Current);
                    return value ?? DBNull.Value;
                });

            mockReader.Setup(r => r.IsDBNull(It.IsAny<int>()))
                .Returns<int>(i => properties[i].GetValue(enumerator.Current) == null);

            mockReader.Setup(r => r[It.IsAny<int>()])
                .Returns<int>(i => properties[i].GetValue(enumerator.Current) ?? DBNull.Value);

            mockReader.Setup(r => r[It.IsAny<string>()])
                .Returns<string>(name =>
                {
                    var prop = properties.First(p => p.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
                    return prop.GetValue(enumerator.Current) ?? DBNull.Value;
                });

            return mockReader;
        }
    }

    internal class FakeDataReader : DbDataReader
    {
        private readonly List<Dictionary<string, object>> _rows;
        private int _rowIndex = -1;

        public FakeDataReader(IEnumerable<Dictionary<string, object>> rows)
        {
            _rows = rows?.ToList() ?? throw new ArgumentNullException(nameof(rows));
        }

        public override bool Read() => ++_rowIndex < _rows.Count;

        public override int FieldCount => _rows.Count > 0 ? _rows[_rowIndex].Count : 0;

        public override object this[string name] => _rows[_rowIndex][name];

        public override object this[int ordinal] => _rows[_rowIndex].Values.ElementAt(ordinal);

        public override bool HasRows => _rows.Count > 0;

        public override bool IsClosed => false;

        public override int RecordsAffected => 0;

        public override int Depth => 0;

        public override bool NextResult() => false;

        public override string GetName(int ordinal) => _rows[_rowIndex].Keys.ElementAt(ordinal);

        public override int GetOrdinal(string name)
        {
            var keys = _rows[_rowIndex].Keys.ToList();
            return keys.IndexOf(name);
        }

        public override object GetValue(int ordinal) => _rows[_rowIndex].Values.ElementAt(ordinal);

        public override int GetValues(object[] values)
        {
            var dict = _rows[_rowIndex];
            int i = 0;
            foreach (var val in dict.Values)
            {
                values[i++] = val;
            }
            return dict.Count;
        }

        public override string GetDataTypeName(int ordinal) =>
            _rows[_rowIndex].Values.ElementAt(ordinal).GetType().Name;

        public override Type GetFieldType(int ordinal) =>
            _rows[_rowIndex].Values.ElementAt(ordinal).GetType();

        // Implement strongly-typed getters as needed
        public override string GetString(int ordinal) => (string)GetValue(ordinal);
        public override int GetInt32(int ordinal) => (int)GetValue(ordinal);
        public override bool GetBoolean(int ordinal) => (bool)GetValue(ordinal);

        // Required overrides that we won’t use → throw for now
        public override bool IsDBNull(int ordinal) => GetValue(ordinal) == null || GetValue(ordinal) == DBNull.Value;
        public override int VisibleFieldCount => FieldCount;

        public override System.Collections.IEnumerator GetEnumerator() => _rows.GetEnumerator();

        public override void Close() { /* nothing to do */ }

        public override long GetBytes(int ordinal, long dataOffset, byte[] buffer, int bufferOffset, int length)
            => throw new NotImplementedException();

        public override long GetChars(int ordinal, long dataOffset, char[] buffer, int bufferOffset, int length)
            => throw new NotImplementedException();

        public override Guid GetGuid(int ordinal) => (Guid)GetValue(ordinal);
        public override short GetInt16(int ordinal) => (short)GetValue(ordinal);
        public override long GetInt64(int ordinal) => (long)GetValue(ordinal);
        public override DateTime GetDateTime(int ordinal) => (DateTime)GetValue(ordinal);
        public override decimal GetDecimal(int ordinal) => (decimal)GetValue(ordinal);
        public override double GetDouble(int ordinal) => (double)GetValue(ordinal);
        public override float GetFloat(int ordinal) => (float)GetValue(ordinal);

        public override byte GetByte(int ordinal)
        {
            throw new NotImplementedException();
        }

        public override char GetChar(int ordinal)
        {
            throw new NotImplementedException();
        }
    }
}
