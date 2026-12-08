using FinalProject.ViewModels;
using FluentValidation;

namespace FinalProject.Validators
{
    public class VideoUpdateVMValidator : AbstractValidator<VideoUpdateVM>
    {
        public VideoUpdateVMValidator()
        {
            RuleFor(x => x.Title)
                 .NotEmpty().WithMessage("Başlıq boş ola bilməz!")
                 .MinimumLength(2).WithMessage("Başlıq ən azı 2 simvol olmalıdır.")
                 .MaximumLength(128).WithMessage("Başlıq maksimum 128 simvol ola bilər.");

            // Description - Maksimum uzunluq
            RuleFor(x => x.Description)
                .MaximumLength(1000).WithMessage("Açıqlama maksimum 1000 simvol ola bilər.");

            // Language - Required və uzunluq
            RuleFor(x => x.Language)
                .NotEmpty().WithMessage("Dil boş ola bilməz!")
                .MaximumLength(30).WithMessage("Dil maksimum 30 simvol ola bilər.");

            // GenreIds - Required (ən azı bir janr)
            RuleFor(x => x.GenreIds)
                .NotNull().WithMessage("Janr seçilməlidir!")
                .Must(list => list != null && list.Count > 0)
                .WithMessage("Ən azı bir janr seçilməlidir!");

            // TagIds - Required (ən azı bir tag)
            RuleFor(x => x.TagIds)
                .NotNull().WithMessage("Tag seçilməlidir!")
                .Must(list => list != null && list.Count > 0)
                .WithMessage("Ən azı bir tag seçilməlidir!");

            // Duration - Required və 1 dəqiqədən böyük olmalıdır
            RuleFor(x => x.Duration)
                .NotNull().WithMessage("Müddət boş ola bilməz!")
                .Must(ts => ts.HasValue && ts.Value > TimeSpan.Zero)
                .WithMessage("Müddət 1 dəqiqədən böyük olmalıdır.");

            // ReleaseDate - Required və bugündən kiçik olmamalıdır
            RuleFor(x => x.ReleaseDate)
                .NotNull().WithMessage("Çıxış tarixi boş ola bilməz!")
                .Must(date => date.HasValue && date.Value.Date >= DateTime.Today)
                .WithMessage("Çıxış tarixi bu gün və ya gələcək tarix olmalıdır.");

            // AgeRestriction - varsa, aralıq yoxlanır
            When(x => x.AgeRestriction.HasValue, () =>
            {
                RuleFor(x => x.AgeRestriction.Value)
                    .GreaterThanOrEqualTo((byte)0).WithMessage("Yaş məhdudiyyəti 0-dan kiçik ola bilməz.")
                    .LessThanOrEqualTo((byte)21).WithMessage("Yaş məhdudiyyəti 21-dən böyük ola bilməz.");
            });

            // VideoFile validation (əgər fayl seçilibsə)
            When(x => x.VideoFile != null, () =>
            {
                RuleFor(x => x.VideoFile.ContentType)
                    .Must(type => type.StartsWith("video/"))
                    .WithMessage("Yalnız video fayllara icazə verilir.");
                RuleFor(x => x.VideoFile.Length)
                    .LessThanOrEqualTo(500_000_000)
                    .WithMessage("Video faylın ölçüsü 500MB-dan çox olmamalıdır.");
            });

            // TrailerFile validation
            When(x => x.TrailerFile != null, () =>
            {
                RuleFor(x => x.TrailerFile.ContentType)
                    .Must(type => type.StartsWith("video/"))
                    .WithMessage("Yalnız trailer video fayllara icazə verilir.");
                RuleFor(x => x.TrailerFile.Length)
                    .LessThanOrEqualTo(200_000_000)
                    .WithMessage("Trailer faylın ölçüsü 200MB-dan çox olmamalıdır.");
            });

            // ThumbnailImageFile validation
            When(x => x.ThumbnailImageFile != null, () =>
            {
                RuleFor(x => x.ThumbnailImageFile.ContentType)
                    .Must(type => type.StartsWith("image/"))
                    .WithMessage("Yalnız şəkil fayllara icazə verilir.");
                RuleFor(x => x.ThumbnailImageFile.Length)
                    .LessThanOrEqualTo(5_000_000)
                    .WithMessage("Şəkil faylın ölçüsü 5MB-dan çox olmamalıdır.");
            });
        }
    }
}