namespace CashFlow.Domain.Models.Errors
{
    public class ResponseErroJson
    {
        public List<string> Errors { get; set; } = new();

        public ResponseErroJson(string message)
        {
            Errors = [message];
        }
        public ResponseErroJson(List<string> errors)
        {
            Errors = errors;
        }
    }
}
