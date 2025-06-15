using FinalProject.ViewModels;
using FluentValidation;

namespace FinalProject.Validators
{
    public class LoginValidator:AbstractValidator<LoginVM>
    {
        public LoginValidator()
        {
            RuleFor(x => x.UsernameOrEmail)
                .NotEmpty().WithMessage("Username or Email is required");

            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("Password is required");
        }
    }
}