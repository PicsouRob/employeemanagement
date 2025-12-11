using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Api.Filters
{
    public class ApiExceptionFilter : IExceptionFilter
    {
        public void OnException(ExceptionContext context)
        {
            var response = new
            {
                success = false,
                message = context.Exception.Message
            };

            // Validations error or 400
            if (context.Exception is InvalidOperationException ||
                context.Exception is ArgumentException ||
                context.Exception is UnauthorizedAccessException)
            {
                response = new { success = false, message = context.Exception.Message };
                context.Result = new BadRequestObjectResult(response);
                context.HttpContext.Response.StatusCode = 400;
            }
            // Inexpected error
            else
            {
                response = new { success = false, message = response.message };
                context.Result = new ObjectResult(response)
                {
                    StatusCode = 500
                };
            }

            context.ExceptionHandled = true;
        }
    }
}
