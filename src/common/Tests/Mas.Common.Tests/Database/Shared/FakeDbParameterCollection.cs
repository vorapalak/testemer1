using Oracle.ManagedDataAccess.Client;
using System.Collections;
using System.Data.Common;

namespace Mas.Common.Tests.Database.Shared
{
    public class FakeDbParameterCollection : DbParameterCollection
    {
        private readonly List<OracleParameter> _parameters = new();

        public override int Add(object value)
        {
            _parameters.Add((OracleParameter)value);
            return _parameters.Count - 1;
        }
        public override void AddRange(Array values)
        {
            foreach (var v in values)
            {
                Add(v);
            }
        }
        public override int Count => _parameters.Count;
        public override object SyncRoot => new object();
        public override int IndexOf(string parameterName) => _parameters.FindIndex(p => p.ParameterName == parameterName);
        public override int IndexOf(object value) => _parameters.IndexOf((OracleParameter)value);
        public override void Insert(int index, object value) => _parameters.Insert(index, (OracleParameter)value);
        public override void Remove(object value) => _parameters.Remove((OracleParameter)value);
        public override void RemoveAt(int index) => _parameters.RemoveAt(index);
        public override void RemoveAt(string parameterName) => _parameters.RemoveAll(p => p.ParameterName == parameterName);
        public override bool Contains(object value) => _parameters.Contains((OracleParameter)value);
        public override bool Contains(string value) => _parameters.Any(p => p.ParameterName == value);
        public override void Clear() => _parameters.Clear();
        public override void CopyTo(Array array, int index) => _parameters.ToArray().CopyTo(array, index);
        protected override OracleParameter GetParameter(int index) => _parameters[index];
        protected override OracleParameter GetParameter(string parameterName) => _parameters.First(p => p.ParameterName == parameterName);
        protected override void SetParameter(int index, DbParameter value) => _parameters[index] = (OracleParameter)value;
        protected override void SetParameter(string parameterName, DbParameter value)
        {
            var idx = _parameters.FindIndex(p => p.ParameterName == parameterName);
            if (idx >= 0)
            {
                _parameters[idx] = (OracleParameter)value;
            }
            else
            {
                _parameters.Add((OracleParameter)value);
            }
        }
        public override IEnumerator GetEnumerator() => _parameters.GetEnumerator();
    }
}
