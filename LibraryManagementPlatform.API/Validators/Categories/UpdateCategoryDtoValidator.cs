using FluentValidation;
using LibraryManagementPlatform.API.DTOs.Requests;

namespace LibraryManagementPlatform.API.Validators.Categories;

public class UpdateCategoryDtoValidator : AbstractValidator<UpdateCategoryRequest>
{
    public UpdateCategoryDtoValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(50);
    }
}