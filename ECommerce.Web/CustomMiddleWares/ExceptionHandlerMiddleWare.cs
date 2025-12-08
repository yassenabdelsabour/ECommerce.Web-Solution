using E_Commerce.Services.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Web.CustomMiddleWares
{
    public class ExceptionHandlerMiddleWare
    {
        private readonly RequestDelegate next;
        private readonly ILogger<ExceptionHandlerMiddleWare> logger;
        public ExceptionHandlerMiddleWare(RequestDelegate Next,ILogger<ExceptionHandlerMiddleWare> logger) 
        {
            next = Next;
            this.logger = logger;
        }
        public async Task InvokeAsync(HttpContext httpContext)
        {
            try
            {
                await next.Invoke(httpContext);
                await HandleNotFoundEndPointAsync(httpContext);

            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Somthing Went Wrong");
                httpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;
                var Problem = new ProblemDetails()
                {
                    Title = "An UnExpected Error Occured ",
                    Detail = ex.Message,
                    Instance = httpContext.Request.Path,
                    Status = ex switch    
                    {
                        NotFoundException => StatusCodes.Status404NotFound,
                        _=>StatusCodes.Status500InternalServerError,
                    }
                    
                };
                httpContext.Response.StatusCode = Problem.Status.Value;
               await httpContext.Response.WriteAsJsonAsync(Problem);

            }
        }

        private static async Task HandleNotFoundEndPointAsync(HttpContext context)
        {
            if (context.Response.StatusCode == StatusCodes.Status404NotFound&&!context.Response.HasStarted)
            {
                var Problem = new ProblemDetails()
                {
                    Title = " Error Will Processing The Http Request - Endpoint Not Found ",
                    Status = StatusCodes.Status404NotFound,
                    Detail = $"Endpoint {context.Request.Path} Not Found",
                    Instance = context.Request.Path
                };
                await context.Response.WriteAsJsonAsync(Problem);
            }
        }
    }
}
