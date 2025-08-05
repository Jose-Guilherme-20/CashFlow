
using System.Globalization;

namespace CashFlow.API.Middleware
{
    public class CultureMiddleware 
    {
        private readonly RequestDelegate _next;

        public CultureMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var suppotedLanguages = CultureInfo.GetCultures(CultureTypes.AllCultures).ToList();

            var requestCulture = context.Request.Headers.AcceptLanguage.FirstOrDefault();

            var cultureInfo = new CultureInfo("en");

            if(string.IsNullOrWhiteSpace(requestCulture) == false 
                && suppotedLanguages.Exists(l => l.Name.Equals(requestCulture)))
            {
                cultureInfo = new CultureInfo(requestCulture);
            }

            CultureInfo.CurrentCulture = cultureInfo;
            CultureInfo.CurrentUICulture = cultureInfo;

            await _next(context);
        }
    }
}
