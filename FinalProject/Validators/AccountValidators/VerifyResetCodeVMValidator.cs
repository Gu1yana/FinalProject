using FinalProject.ViewModels;
using FluentValidation;

namespace FinalProject.Validators;

public class VerifyResetCodeVMValidator : AbstractValidator<VerifyResetCodeVM>
{
    public VerifyResetCodeVMValidator()
    {
        RuleFor(x => x.Code)
            .NotEmpty().WithMessage("Kod boş ola bilməz.")
            .Length(6).WithMessage("Kod 6 simvoldan ibarət olmalıdır.");

        RuleFor(x => x.NewPassword)
            .NotEmpty().WithMessage("Yeni parol boş ola bilməz.")
            .MinimumLength(8).WithMessage("Yeni parol ən azı 8 simvol olmalıdır.");

        RuleFor(x => x.RepeatNewPassword)
            .Equal(x => x.NewPassword).WithMessage("Yeni parollar uyğun deyil.");
    }
}