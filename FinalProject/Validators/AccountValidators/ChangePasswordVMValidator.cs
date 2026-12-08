using FinalProject.ViewModels;
using FluentValidation;

namespace FinalProject.Validators;

public class ChangePasswordVMValidator:AbstractValidator<ChangePasswordVM>
{
    public ChangePasswordVMValidator()
    {
        RuleFor(x => x.CurrentPassword)
               .NotEmpty().WithMessage("Cari şifrə boş ola bilməz.");

        RuleFor(x => x.NewPassword)
                    .NotEmpty().WithMessage("Yeni şifrə boş ola bilməz.")
                    .MinimumLength(6).WithMessage("Yeni şifrə ən azı 6 simvol olmalıdır.");

        RuleFor(x => x.RepeatNewPassword)
                    .NotEmpty().WithMessage("Yeni şifrəni təkrar daxil edin.")
                    .Equal(x => x.NewPassword).WithMessage("Şifrələr uyğun deyil.");
    }
}