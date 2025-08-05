
namespace CashFlow.Communication.Requests.Expense.Create
{
    public class RequestCreateExpenseViewModel
    {
        public string Description { get; set; } = string.Empty;
        public decimal Value { get; set; }
        public DateTime Date { get; set; }
        public int PaymentMethodEnum { get; set; }
 
    }
}
