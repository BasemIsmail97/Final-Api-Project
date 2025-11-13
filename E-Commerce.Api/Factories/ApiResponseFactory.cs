using Microsoft.AspNetCore.Mvc;
using Shared.ErrorModels;

namespace E_Commerce.Api.Factories
{
    public class ApiResponseFactory
    {
        public static IActionResult CustomerValidationErrorResponse(ActionContext context)
        {
            var errors = context.ModelState.Where(E => E.Value?.Errors.Any() == true).Select(error => new ValidationError()
            {
                Field = error.Key,
                Errors = error.Value?.Errors.Select(error => error.ErrorMessage) ?? new List<string>()



            });
            var response = new ValidationErrorResponse()
            {
                Errors = errors,
                StatusCode =StatusCodes.Status400BadRequest,
                ErrorMessage="One or more validation error happend"
            };
            return new  BadRequestObjectResult(response);
        }

    }
}
