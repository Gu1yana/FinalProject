using FinalProject.ViewModels;
using FluentValidation;

namespace FinalProject.Validators
{
    public class SubscriptionPlanCreateVMValidator:AbstractValidator<SubscriptionPlanCreateVM>
    {
        public SubscriptionPlanCreateVMValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Plan adı boş ola bilməz.")
                .MaximumLength(100).WithMessage("Plan adı maksimum 100 simvol ola bilər.");

            RuleFor(x => x.Description)
                .NotEmpty().WithMessage("Açıqlama boş ola bilməz.")
                .MaximumLength(500).WithMessage("Açıqlama maksimum 500 simvol ola bilər.");

            RuleFor(x => x.Price)
                .GreaterThanOrEqualTo(0).WithMessage("Qiymət mənfi ola bilməz.");

            RuleFor(x => x.DurationInDays)
                .InclusiveBetween(1, 365).WithMessage("Müddət 1 ilə 365 gün arasında olmalıdır.");
        }
    }
}