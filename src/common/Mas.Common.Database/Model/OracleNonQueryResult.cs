using Mas.Common.Guard;

namespace Mas.Common.Database.Model
{
    public class OracleNonQueryResult
    {
        public OracleNonQueryResult(IEnumerable<OracleDbParameter> responseParameters, int output)
        {
            ResponseParameters = Verify.If.Null(responseParameters);
            Output = output;
        }
        public IEnumerable<OracleDbParameter> ResponseParameters { get; }
        public int Output { get; }
    }
}
