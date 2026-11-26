using FluentValidation.Results;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagementPlatform.API.Extensions;

public static class Validation
{
    public static ProblemHttpResult ToProblem(this ValidationResult result)
    {
        return TypedResults.Problem(new ValidationProblemDetails(result.ToDictionary())
        {
                Status = StatusCodes.Status400BadRequest
        });
    }
}