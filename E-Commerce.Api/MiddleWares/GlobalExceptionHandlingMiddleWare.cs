using Domain.Exceptions;
using Domain.Exceptions.notFoundExceptions;
using Shared.ErrorModels;
using System.Runtime.InteropServices;

namespace E_Commerce.Api.MiddleWares
{
    public class GlobalExceptionHandlingMiddleWare
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<GlobalExceptionHandlingMiddleWare> _logger;

        public GlobalExceptionHandlingMiddleWare(RequestDelegate next,ILogger<GlobalExceptionHandlingMiddleWare> logger)
        {
            _next = next;
            _logger = logger;
        }
        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
                if (context.Response.StatusCode == StatusCodes.Status404NotFound)
                    await HandleNotFoundApiAsync(context);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Something went wrong : {ex.Message}");
                await HandleExceptionAsync(context, ex);

            }
        }

        private async Task HandleNotFoundApiAsync(HttpContext context)
        {
           context.Response.ContentType = "application/json";
            var response = new ErrorDetails()
            {
                StatusCode = StatusCodes.Status404NotFound,
                ErrorMessage =$"The endpoint wit url {context.Request.Path} not found"
            }.ToString();
            await context.Response.WriteAsync(response);
        }

        private async Task HandleExceptionAsync(HttpContext context, Exception ex)
        {
            context.Response.ContentType = "application/json";
            
            var respones = new ErrorDetails()
            {
                
                ErrorMessage = ex.Message
            };
            context.Response.StatusCode = ex switch
            {
                NotFoundExceptions => StatusCodes.Status404NotFound,
                UnAuthorizedException=> StatusCodes.Status401Unauthorized,
                ValidationException validationException => HandleValidationException(validationException,respones),
                (_) => StatusCodes.Status500InternalServerError,
            };
            respones.StatusCode = context.Response.StatusCode;
            await context.Response.WriteAsync(respones.ToString());
        }

        private int HandleValidationException(ValidationException validationException, ErrorDetails respones)
        {
           respones.Errors= validationException.Errors;
            return StatusCodes.Status400BadRequest;

        }
    }
}
