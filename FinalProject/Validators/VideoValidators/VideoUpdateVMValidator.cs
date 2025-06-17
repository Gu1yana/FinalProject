using FinalProject.ViewModels;
using FluentValidation;

namespace FinalProject.Validators
{
    public class VideoUpdateVMValidator : AbstractValidator<VideoUpdateVM>
    {
        public VideoUpdateVMValidator()
        {
            //RuleFor(x => x.Language)
            //    .MaximumLength(30)
            //    .WithMessage("");

            //RuleFor(x => x.Title)
            //     .MinimumLength(2).WithMessage("Title must be at least 2 characters.")
            //     .MaximumLength(128).WithMessage("Title cannot be longer than 128 characters.");

            //RuleFor(x => x.Description)
            //    .MaximumLength(400).WithMessage("Description cannot exceed 400 characters.");


            //When(x => x.VideoFile != null, () =>
            //{
            //    RuleFor(x => x.VideoFile!.ContentType)
            //    .Must(x => x.StartsWith("video/")).WithMessage("Only video files are allowed.");
            //});

            When(x => !string.IsNullOrWhiteSpace(x.Title), () =>
            {
                RuleFor(x => x.Title)
                    .MinimumLength(2).WithMessage("Title must be at least 2 characters.")
                    .MaximumLength(128).WithMessage("Title cannot be longer than 128 characters.");
            });

            When(x => !string.IsNullOrWhiteSpace(x.Description), () =>
            {
                RuleFor(x => x.Description)
                    .MaximumLength(400).WithMessage("Description cannot exceed 400 characters.");
            });

            When(x => !string.IsNullOrWhiteSpace(x.Language), () =>
            {
                RuleFor(x => x.Language)
                    .MaximumLength(30).WithMessage("Language cannot be longer than 30 characters.");
            });

            When(x => x.VideoFile != null, () =>
            {
                RuleFor(x => x.VideoFile!.ContentType)
                    .Must(type => type.StartsWith("video/"))
                    .WithMessage("Only video files are allowed.");

                RuleFor(x => x.VideoFile!.Length)
                    .LessThanOrEqualTo(500_000_000)
                    .WithMessage("Video file size cannot exceed 500MB.");
            });

            When(x => x.TrailerFile != null, () =>
            {
                RuleFor(x => x.TrailerFile!.ContentType)
                    .Must(type => type.StartsWith("video/"))
                    .WithMessage("Only trailer video files are allowed.");

                RuleFor(x => x.TrailerFile!.Length)
                    .LessThanOrEqualTo(200_000_000)
                    .WithMessage("Trailer file size cannot exceed 200MB.");
            });

            When(x => x.ThumbnailImageFile != null, () =>
            {
                RuleFor(x => x.ThumbnailImageFile!.ContentType)
                    .Must(type => type.StartsWith("image/"))
                    .WithMessage("Only image files are allowed for thumbnails.");

                RuleFor(x => x.ThumbnailImageFile!.Length)
                    .LessThanOrEqualTo(5_000_000)
                    .WithMessage("Thumbnail image size cannot exceed 5MB.");
            });

            When(x => x.Duration.HasValue, () =>
            {
                RuleFor(x => x.Duration)
                    .GreaterThan(TimeSpan.Zero)
                    .WithMessage("Duration must be greater than zero.");
            });

            When(x => x.ReleaseDate.HasValue, () =>
            {
                RuleFor(x => x.ReleaseDate!.Value)
                    .GreaterThanOrEqualTo(DateTime.Today)
                    .WithMessage("Release date must be today or a future date.");
            });
            //When(x => x.ReleaseDate.HasValue, () =>
            //{
            //    RuleFor(x => x.ReleaseDate)
            //        .LessThanOrEqualTo(DateTime.Today.AddDays(1))
            //        .WithMessage("Release date must be today or in the past.");
            //});
        }
    }
}
