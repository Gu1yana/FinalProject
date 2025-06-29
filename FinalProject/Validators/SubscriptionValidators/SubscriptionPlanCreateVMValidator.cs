using FinalProject.ViewModels;
using FluentValidation;

namespace FinalProject.Validators
{
    public class SubscriptionPlanCreateVMValidator:AbstractValidator<SubscriptionPlanCreateVM>
    {
        public SubscriptionPlanCreateVMValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Plan name cannot be empty.")
                .MaximumLength(100).WithMessage("Plan name must be at most 100 characters.");

            RuleFor(x => x.Description)
                .NotEmpty().WithMessage("Description cannot be empty.")
                .MaximumLength(500).WithMessage("Description must be at most 500 characters.");

            RuleFor(x => x.Price)
                .GreaterThanOrEqualTo(0).WithMessage("Price cannot be negative.");

            RuleFor(x => x.DurationInDays)
                .InclusiveBetween(1, 365).WithMessage("Duration must be between 1 and 365 days.");
        }
    }
}