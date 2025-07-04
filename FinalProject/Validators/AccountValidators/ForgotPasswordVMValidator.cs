using FinalProject.ViewModels;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace FinalProject.Validators;

	public class ForgotPasswordVMValidator:AbstractValidator<ForgotPasswordVM>
	{
    public ForgotPasswordVMValidator()
    {
    RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email boş ola bilməz.")
            .EmailAddress().WithMessage("Düzgün email daxil edin.");
        
    }
	}