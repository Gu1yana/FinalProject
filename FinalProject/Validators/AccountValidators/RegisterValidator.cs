using FinalProject.ViewModels;
using FluentValidation;

namespace FinalProject.Validators
{
    public class RegisterValidator:AbstractValidator<RegisterVM>
    {
        public RegisterValidator()
        {
            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email is required")
                .MaximumLength(200).WithMessage("Email must be at most 200 characters long")
                .EmailAddress().WithMessage("Invalid email format");

            RuleFor(x => x.FirstName)
                .NotEmpty().WithMessage("First Name is required")
                .MaximumLength(30).WithMessage("First Name must be at most 30 characters");

            RuleFor(x => x.LastName)
                .NotEmpty().WithMessage("Last Name is required")
                .MaximumLength(30).WithMessage("Last Name must be at most 30 characters");

            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("Password is required")
                .MinimumLength(8).WithMessage("Password must be at least 8 characters")
                .Must(x => x.Any(char.IsUpper))
                .WithMessage("Password must contain at least one uppercase letter")
                .Must(x => x.Any(char.IsLower))
                .WithMessage("Password must contain at least one lowercase letter")
                .Must(x => x.Any(char.IsDigit))
                .WithMessage("Password must contain at least one digit");

            RuleFor(x => x.RepeatPassword)
                .Equal(x => x.Password).WithMessage("Password do not match");
        }
    }
}