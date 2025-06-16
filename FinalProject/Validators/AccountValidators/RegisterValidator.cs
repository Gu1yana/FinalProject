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

            RuleFor(x => x.Username)
                .NotEmpty().WithMessage("Username is required")
                .MinimumLength(5).WithMessage("Username must be at least 5 characters long")
                .MaximumLength(64).WithMessage("Username must be at most 64 characters long");

            RuleFor(x => x.FirstName)
                .NotEmpty().WithMessage("First Name is required")
                .MinimumLength(3).WithMessage("First name must be at least 3 characters long")
                .MaximumLength(30).WithMessage("First Name must be at most 30 characters");

            RuleFor(x => x.LastName)
                .NotEmpty().WithMessage("Last Name is required")
                .MinimumLength(3).WithMessage("Last name must be at least 3 characters long")
                .MaximumLength(30).WithMessage("Last Name must be at most 30 characters");

            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("Password is required")
                .MinimumLength(8).WithMessage("Password must be at least 8 characters")
                .Must(x => !string.IsNullOrEmpty(x)&& x.Any(char.IsUpper))
                .WithMessage("Password must contain at least one uppercase letter")
                .Must(x =>!string.IsNullOrEmpty(x) && x.Any(char.IsLower))
                .WithMessage("Password must contain at least one lowercase letter")
                .Must(x =>!string.IsNullOrEmpty(x) && x.Any(char.IsDigit))
                .WithMessage("Password must contain at least one digit");

            RuleFor(x => x.RepeatPassword)
                .NotEmpty().WithMessage("Repeat Password is required")
                .Equal(x => x.Password).WithMessage("Password do not match");
        }
    }
}