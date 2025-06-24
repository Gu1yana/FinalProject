using FinalProject.ViewModels;
using FluentValidation;

namespace FinalProject.Validators
{
    public class ActorCreateVMValidator:AbstractValidator<ActorCreateVM>
    {
        public ActorCreateVMValidator()
        {
            RuleFor(x => x.FullName).NotEmpty().MaximumLength(64).WithMessage("Is too long");
            RuleFor(x => x.ImageFile).NotNull().WithMessage("Image file is required.")
                .Must(file => file.ContentType == "image/png" || file.ContentType=="image/webp"|| file.ContentType == "image/jpeg")
                .WithMessage("Only JPEG or PNG images are allowed.")
                .Must(file => file.Length <= 2 * 1024 * 1024)
                .WithMessage("Image size must not exceed 2MB.");
        }
    }
}