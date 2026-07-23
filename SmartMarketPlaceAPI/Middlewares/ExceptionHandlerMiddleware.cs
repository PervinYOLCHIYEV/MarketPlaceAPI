using System.Net;
using System.Reflection.Metadata;
using System.Text;
using Azure;
using Microsoft.AspNetCore.Http;
using Serilog;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace SmartMarketPlaceAPI.Middlewares
{
    public class ExceptionHandlerMiddleware
    {
        private readonly ILogger<ExceptionHandlerMiddleware> logger;
        private readonly RequestDelegate next;

        public ExceptionHandlerMiddleware(ILogger<ExceptionHandlerMiddleware> logger,
            RequestDelegate next)
        {
            this.logger = logger;
            this.next = next;
        }

        public async Task InvokeAsync(HttpContext httpContext)
        {
            try
            {
                await next(httpContext);
            }
            catch (Exception ex)
            {
                var errorId = Guid.NewGuid();

                //Log this exception
                logger.LogError(ex, $"{errorId} : {ex.Message}");

                //Return A Custom Error Response
                httpContext.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                httpContext.Response.ContentType = "application/json";   //what is this one ? why we are using it ?:ContentType tells the client what type of data the server is sending.
                                                                         //why exactly  like this one ? :The response will be JSON.
                                                                         //Other examples: "text/html" → HTML page
                                                                         //"text/plain" → plain text
                                                                         //"application/xml" → XML

                var error = new
                {
                    Id = errorId,
                    ErrorMessage = ex.Message,
                    InnerException = ex.InnerException?.Message,
                    StackTrace = ex.StackTrace
                };

                await httpContext.Response.WriteAsJsonAsync(error);  //what is this one ? Why we are  writing it like this one ? 
            }
        }
    }
}
//1. Request enters middleware
//2. try starts
//3.next(httpContext) → sends request forward
//4.Controller runs
//5. ❌ Error happens
//6.Exception travels back
//7. catch block catches it
//8.You handle it(log +response)