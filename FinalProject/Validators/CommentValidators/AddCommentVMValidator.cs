using FinalProject.ViewModels;
using FluentValidation;
namespace FinalProject.Validators;

public class AddCommentVMValidator: AbstractValidator<AddCommentVM>
{
    public AddCommentVMValidator()
    {
        RuleFor(x => x.Text)
                   .NotEmpty().WithMessage("Şərh boş ola bilməz!")
                   .MaximumLength(1000).WithMessage("Şərh maksimum 1000 simvol ola bilər!");

        RuleFor(x => x.Rating)
            .InclusiveBetween(1, 5)
            .WithMessage("Rating 1-dən 5-ə qədər olmalıdır.");
    }
}