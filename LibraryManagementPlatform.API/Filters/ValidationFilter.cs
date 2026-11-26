using FluentValidation;
using LibraryManagementPlatform.API.DTOs.Requests;

namespace LibraryManagementPlatform.API.Filters;

// T is current dto in the context
public class ValidationFilter<T> : IEndpointFilter where T : class
{
    public async ValueTask<object?> InvokeAsync(
        EndpointFilterInvocationContext context, 
        EndpointFilterDelegate next)
    {
        var dto = context.Arguments.OfType<T>().FirstOrDefault();
        var smth = context.HttpContext.RequestServices;
        var validator =     smth.GetRequiredService<IValidator<T>>();
        var validationResult = await validator.ValidateAsync(dto);
        if (!validationResult.IsValid)
        {
            return Results.ValidationProblem(validationResult.ToDictionary());
        }
        return await next(context);
    }
}