using Mas.Common.Guard;

namespace Mas.Common.Database.Model
{
    [CLSCompliant(false)]
    public class MySqlNonQueryResult
    {
        public MySqlNonQueryResult(IEnumerable<MySqlDbParameter> responseParameters, int output)
        {
            ResponseParameters = Verify.If.Null(responseParameters);
            Output = output;
        }
        public IEnumerable<MySqlDbParameter> ResponseParameters { get; }
        public int Output { get; }
    }
}
