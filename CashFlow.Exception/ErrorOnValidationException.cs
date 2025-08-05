
using CashFlow.Exception.ExceptionBase;

namespace CashFlow.Exception
{
    public class ErrorOnValidationException : CashFlowException
    {
        public List<string> Errors { get; }

        public ErrorOnValidationException(string message)
        {
            Errors = new List<string> { message };
        }

        public ErrorOnValidationException(List<string> messages)
        {
            Errors = messages;
        }
    }
}
