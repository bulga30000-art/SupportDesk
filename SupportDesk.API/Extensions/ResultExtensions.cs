using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SupportDesk.Application.Common;

namespace SupportDesk.API.Extensions;

public static class ResultExtensions
{
    public static IActionResult ToActionResult<T>(
        this Result<T> result,
        ControllerBase controller,
        Func<T, IActionResult>? onSuccess = null)
    {
        if (result.IsSuccess)
            return onSuccess is null ? controller.Ok(result.Value) : onSuccess(result.Value);

        var error = result.Error!;

        if (error.Type == ErrorType.Validation && error.Details is not null)
        {
            var problem = new ValidationProblemDetails(error.Details.ToDictionary(kv => kv.Key, kv => kv.Value))
            {
                Title = error.Message,
                Status = StatusCodes.Status400BadRequest
            };
            return controller.ValidationProblem(problem);
        }

        var status = error.Type switch
        {
            ErrorType.NotFound => StatusCodes.Status404NotFound,
            ErrorType.Conflict => StatusCodes.Status409Conflict,
            ErrorType.Validation => StatusCodes.Status400BadRequest,
            ErrorType.BusinessRule => StatusCodes.Status422UnprocessableEntity,
            _ => StatusCodes.Status500InternalServerError
        };

        return controller.Problem(title: error.Code, detail: error.Message, statusCode: status);
    }
}