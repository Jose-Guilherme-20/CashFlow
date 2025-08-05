using System.Threading.Tasks;
using CashFlow.Application.Handles.Expense.Create;
using CashFlow.Communication.Requests.Expense.Create;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CashFlow.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ExpenseController : ControllerBase
    {

        [HttpPost]
        public async Task<IActionResult> CreateExpense([FromBody] RequestCreateExpenseViewModel request)
        {
            var userCase = new CreateExpenseUseCase();

            var response = await userCase.Execute(request);

            return Ok(response);
        }
    }
}
