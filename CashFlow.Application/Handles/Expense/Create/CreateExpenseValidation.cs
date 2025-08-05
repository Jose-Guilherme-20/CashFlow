
using CashFlow.Communication.Requests.Expense.Create;
using CashFlow.Exception;
using FluentValidation;

namespace CashFlow.Application.Handles.Expense.Create
{
    public class CreateExpenseValidation : AbstractValidator<RequestCreateExpenseViewModel>
    {
        public CreateExpenseValidation()
        {
            RuleFor(x => x.Value)
                .GreaterThan(0).WithMessage(ResourceErroMessages.AMOUNT_MUST_BE_GREATER_THAN_ZERO);
            RuleFor(x => x.Date)
                .LessThanOrEqualTo(DateTime.Now).WithMessage(ResourceErroMessages.EXPENSES_CANNOT_FOR_THE_FUTURE);
            RuleFor(x => x.PaymentMethodEnum)
                .InclusiveBetween(1, 5).WithMessage(ResourceErroMessages.PAYMENT_TYPE_INVALID);
        }
    }
}
