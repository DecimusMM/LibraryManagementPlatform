using FluentValidation;
using FluentValidation.Validators;
using LibraryManagementPlatform.API.DTOs.Requests;

namespace LibraryManagementPlatform.API.Validators.Categories;

public class CreateCategoryDtoValidator : AbstractValidator<CreateCategoryRequest>
{
    public CreateCategoryDtoValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(50);
    }
}