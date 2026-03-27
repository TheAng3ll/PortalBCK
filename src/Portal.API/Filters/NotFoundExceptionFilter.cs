using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Portal.Application.Common;

namespace Portal.API.Filters;

public sealed class NotFoundExceptionFilter : IExceptionFilter
{
    public void OnException(ExceptionContext context)
    {
        if (context.Exception is not NotFoundException ex)
        {
            return;
        }

        context.Result = new NotFoundObjectResult(new { message = ex.Message });
        context.ExceptionHandled = true;
    }
}
