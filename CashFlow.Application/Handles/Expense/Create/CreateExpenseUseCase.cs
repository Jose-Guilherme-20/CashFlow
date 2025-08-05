
using CashFlow.Communication.Requests.Expense.Create;
using CashFlow.Communication.Responses.Expense.Create;
using CashFlow.Exception;

namespace CashFlow.Application.Handles.Expense.Create
{
    public class CreateExpenseUseCase
    {
        public async Task<ResponseCreateExpenseViewModel> Execute(RequestCreateExpenseViewModel request)
        {
            Validate(request);

            return new ResponseCreateExpenseViewModel
            {
                Id = 1
            };
        }

        private void Validate(RequestCreateExpenseViewModel request)
        {
            var validate = new CreateExpenseValidation();

            var isValid = validate.Validate(request);

            if (!isValid.IsValid)
            {
                var errorMessage = isValid.Errors.Select(x => x.ErrorMessage).ToList();
                throw new ErrorOnValidationException(errorMessage);
            }
        }
    }
}
