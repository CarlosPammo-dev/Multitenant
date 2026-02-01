using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using University.API.Error;
using University.API.Error.Critical;

namespace University.API.Filter
{
    public class ErrorFilter : IActionFilter
    {
        public void OnActionExecuted(ActionExecutedContext context)
        {
            if (context.Exception == null)
            {
                return;
            }

            var exception = (context.Exception is AbstractException)
                ? context.Exception as AbstractException
                : new CriticalException(context.Exception);

            exception?.LogException();

            context.Result = new ObjectResult(exception)
            {
                Value = exception?.FriendlyMessage
            };

            context.ExceptionHandled = true;
        }

        public void OnActionExecuting(ActionExecutingContext context)
        {
            
        }
    }
}
