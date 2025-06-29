using FinalProject.ViewModels;
using FluentValidation;
using Microsoft.CodeAnalysis.FlowAnalysis.DataFlow;

namespace FinalProject.Validators
{
    public class SubscriptionPlanUpdateVMValidator:AbstractValidator<SubscriptionPlanUpdateVM>
    {
        public SubscriptionPlanUpdateVMValidator()
        {
            RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("ID düzgün deyil.");

            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Name is required.")
                .MaximumLength(50);

            RuleFor(x => x.Price)
                .GreaterThanOrEqualTo(0).WithMessage("Price must be non-negative.");

            RuleFor(x => x.DurationInDays)
                .GreaterThan(0).WithMessage("Duration must be greater than 0.");
        }
    }
}
