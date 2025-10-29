namespace Mas.Fx.Core.Models
{
    public class ResponseModel
    {
        public int? StatusCode { get; set; }
        public string Message { get; set; }
        public object Value { get; set; }
    }
}
