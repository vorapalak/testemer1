namespace Mas.Api.Core.Models
{
    public class ActionResponse
    {
        public int? StatusCode { get; set; }
        public string? Message { get; set; }
        public bool Success { get; set; } = true;
        public object? Value { get; set; }
    }
}
