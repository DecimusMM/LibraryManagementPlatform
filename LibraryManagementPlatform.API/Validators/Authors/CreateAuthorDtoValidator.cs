using FluentValidation;
using LibraryManagementPlatform.API.DTOs.Requests;

namespace LibraryManagementPlatform.API.Validators.Authors;

public class CreateAuthorDtoValidator : AbstractValidator<CreateAuthorRequest>
{
    public CreateAuthorDtoValidator()
    {
        RuleFor(dto => dto.FirstName )
            .NotEmpty()
            .MinimumLength(2)
            .MaximumLength(50);
        RuleFor(dto => dto.LastName)
            .NotEmpty()
            .MinimumLength(2)
            .MaximumLength(50);
        RuleFor(dto => dto.YearOfBirth)
            .InclusiveBetween(-2000, DateTime.UtcNow.Year)
            .When(dto => dto.YearOfBirth.HasValue);
    }
}