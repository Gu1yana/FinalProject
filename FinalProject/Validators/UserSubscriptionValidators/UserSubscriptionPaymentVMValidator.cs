using FinalProject.ViewModels;
using FluentValidation;

namespace FinalProject.Validators.UserSubscriptionValidators
{
	public class UserSubscriptionPaymentVMValidator:AbstractValidator<UserSubscriptionPaymentVM>
	{
        public UserSubscriptionPaymentVMValidator()
        {
            RuleFor(x => x.CardNumber)
                .NotEmpty().WithMessage("Card number is required.")
                .CreditCard().WithMessage("Card number is invalid.");

            RuleFor(x => x.ExpMonth)
                .InclusiveBetween(1, 12).WithMessage("Expiration month must be between 1 and 12.");

            RuleFor(x => x.ExpYear)
                .GreaterThanOrEqualTo(DateTime.UtcNow.Year).WithMessage("Expiration year must be this year or later.");

            RuleFor(x => x.Cvc)
                .NotEmpty().WithMessage("CVC is required.")
                .Matches(@"^\d{3,4}$").WithMessage("CVC must be 3 or 4 digits.");
        }
    }
}
