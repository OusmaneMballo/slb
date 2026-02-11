using System.Net;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc;

namespace Slb.Prism.RO.Service.Fuse.WebApi
{
    public class ValidationProblemDetailsException : ProblemDetailsException
    {
        public IDictionary<string, string[]> Errors { get; }
        public ValidationProblemDetailsException(string message, IDictionary<string, string[]> errors) : base(message)
        {
            Errors = errors ?? new Dictionary<string, string[]>(0);
        }

        public static ValidationProblemDetailsException Create<T>(string message, IDictionary<string, T> errors) where T : IEnumerable<string>
            => new ValidationProblemDetailsException(message, errors?.ToDictionary(p => p.Key, p => p.Value?.ToArray()));
    }

    public class ProblemDetailsException : Exception
    {
        public ProblemDetailsException(string message, int statusCode = (int)HttpStatusCode.BadRequest) : base(message) => StatusCode = statusCode;

        public int StatusCode { get; }
    }


    public class ProblemDetailsExceptionFilter : IActionFilter, IOrderedFilter
    {
        public int Order => int.MaxValue - 10;

        public void OnActionExecuting(ActionExecutingContext context)
        {
        }

        public void OnActionExecuted(ActionExecutedContext context)
        {
            if (context.Exception == null)
                return;

            ProblemDetails details = null;

            if (context.Exception is ValidationProblemDetailsException vex)
            {
                details = new ValidationProblemDetails(vex.Errors) { Detail = vex.Message, Status = vex.StatusCode };
            }
            else if (context.Exception is ProblemDetailsException pex)
            {
                details = new ProblemDetails() { Detail = pex.Message, Status = pex.StatusCode };
            }

            if (details != null)
            {
                var logger = context.HttpContext.RequestServices.GetService<ILogger>();
                logger.LogError(context.Exception, nameof(ProblemDetailsExceptionFilter));

                context.Result = new ObjectResult(details) { StatusCode = details.Status };
                context.ExceptionHandled = true;
            }
        }
    }
}
