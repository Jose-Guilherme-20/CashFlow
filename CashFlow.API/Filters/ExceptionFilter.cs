using System;
using CashFlow.Domain.Models.Errors;
using CashFlow.Exception;
using CashFlow.Exception.ExceptionBase;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace CashFlow.API.Filters
{
    public class ExceptionFilter : IExceptionFilter
    {
        public void OnException(ExceptionContext context)
        {
            if (context.Exception is CashFlowException)
            {
                HandleCashFlowException(context);
            }
            else
            {
                ThrowUnknownError(context);
            }
        }
        private void HandleCashFlowException(ExceptionContext context)
        {
           if(context.Exception is ErrorOnValidationException)
            {
                var ex = (ErrorOnValidationException) context.Exception;

                var errorResponse = new ResponseErroJson(ex.Errors);
                context.HttpContext.Response.StatusCode = StatusCodes.Status400BadRequest;
                context.Result = new ObjectResult(errorResponse);
            }
          
        }

        private void ThrowUnknownError(ExceptionContext context)
        {
            var erroResponse = new ResponseErroJson("Unknowm error");

            context.HttpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;
            context.Result = new ObjectResult(erroResponse);

        }
    }
}

