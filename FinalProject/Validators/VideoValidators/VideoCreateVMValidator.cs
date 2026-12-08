using FinalProject.ViewModels;
using FluentValidation;
using System.CodeDom;

namespace FinalProject.Validators
{
    public class VideoCreateVMValidator:AbstractValidator<VideoCreateVM>
    {
        public VideoCreateVMValidator()
        {
            RuleFor(x => x.Title)
                .NotEmpty().WithMessage("Title is required")
                .MinimumLength(2).WithMessage("Title must be at least 2 characters.")
                .MaximumLength(128).WithMessage("Title cannot be longer than 128 characters.");

            RuleFor(x => x.Description)
                .NotEmpty().WithMessage("Description is required")
                .MaximumLength(1000).WithMessage("Description cannot exceed 1000 characters.");

            RuleFor(x => x.VideoFile)
                .NotNull().WithMessage("Please upload the video file")
                .Must(v => v!=null && v.ContentType == "video/mp4")
                .WithMessage("Only MP4 format allowed.")
                .Must(v => v!=null && v.Length <= 500 * 1024 * 1024)
                .WithMessage("Video max size 500MB.");

            RuleFor(x => x.TrailerFile)
                .NotNull().WithMessage("Please upload the trailer file")
                .Must(t =>t!=null &&  t.ContentType == "video/mp4")
                .WithMessage("Only MP4 format allowed.")
                .Must(t=>t!=null && t.Length<=200*1024*1024)
                .WithMessage("Trailer max size 200MB.");

            RuleFor(x => x.ThumbnailImageFile)
                .NotNull().WithMessage("Please upload a thumnail image")
                .Must(img =>img!=null &&  img.ContentType.StartsWith("image/"))
                .WithMessage("Only image format allowed.")
                .Must(img=> img != null && img.Length<=2*1024*1024)
                .WithMessage("Max size 2MB. ");

            RuleFor(x => x.ReleaseDate)
                .NotEmpty().WithMessage("Release date is required")
                .GreaterThanOrEqualTo(DateTime.Today).WithMessage("Release date cannot be in the past.");

            RuleFor(x => x.DurationString)
                .NotEmpty().WithMessage("Duration is required.")
                .Must(s=> TimeSpan.TryParse(s, out var result) && result > TimeSpan.Zero)
                .WithMessage("Duration must be a valid time greater than zero.");

            RuleFor(x => x.Language)
                .NotEmpty().WithMessage("Language is required")
                .MaximumLength(32).WithMessage("Language cannot be longer than 32 characters.");

            RuleFor(x => x.AgeRestriction)
                .InclusiveBetween((byte)0, (byte)18)
                .WithMessage("Age restriction must be between 0 and 18.");

            RuleFor(x => x.Tags)
                .Must(tags => tags.Any(t => t.IsSelected))
                .WithMessage("Select at least one tag");

            RuleFor(x => x.Genres)
                .Must(genres => genres.Any(g => g.IsSelected))
                .WithMessage("Select at least one genre");

            RuleFor(x => x.Actors)
                .Must(actors => actors.Any(a => a.IsSelected))
                .WithMessage("Select at least one actor");

            RuleForEach(x => x.Actors)
                .Where(a => a.IsSelected)
                .ChildRules(actor =>
                {
                    actor.RuleFor(x => x.RoleName)
                         .NotEmpty().WithMessage("Role name is required for selected actors.");
                });
        }
    }
}