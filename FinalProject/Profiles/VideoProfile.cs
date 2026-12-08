using AutoMapper;
using FinalProject.ViewModels;

namespace FinalProject.Profiles
{
    public class VideoProfile : Profile
    {
        public VideoProfile()
        {
            CreateMap<Video, VideoDetailVM>()
                 .ForMember(x => x.Genres, x => x.MapFrom(x => x.VideoGenres.Select(x => x.Genre.Name)))
                 .ForMember(x => x.Tags, x => x.MapFrom(x => x.VideoTags.Select(x => x.Tag.Name)))
                 .ForMember(x => x.Actors, x => x.MapFrom(x => x.VideoActors.Select(x => new ActorDetailVM()
                 {
                     FullName = x.Actor.FullName,
                     ImageUrl = x.Actor.ImageUrl,
                     RoleName = x.RoleName,
                 })))
                 .ForMember(x => x.Comments, x => x.MapFrom(x => x.Comments)) // DÜZGÜN YOL!
                 .ReverseMap();

            CreateMap<Video, VideoGetVM>()
                .ForMember(x => x.Tags, x => x.MapFrom(x => x.VideoTags.Select(x => x.Tag.Name)))
                .ForMember(x => x.Genres, x => x.MapFrom(x => x.VideoGenres.Select(x => x.Genre.Name)))
                .ForMember(x => x.Actors, x => x.MapFrom(x => x.VideoActors.Select(x => x.Actor.FullName)))
                .ReverseMap();

            CreateMap<Video, VideoUpdateVM>()
                .ForMember(x => x.TagIds, x => x.MapFrom(x => x.VideoTags.Select(x => x.TagId)))
                .ForMember(x => x.GenreIds, x => x.MapFrom(x => x.VideoGenres.Select(x => x.GenreId)))
                .ForMember(x => x.Actors, x => x.MapFrom(x => x.VideoActors.Select(va => new SelectableItemVM
                {
                    Id = va.ActorId,
                    DisplayName = va.Actor.FullName,
                    IsSelected = true,
                    RoleName = va.RoleName
                })))
                .ReverseMap()
                .ForMember(x => x.VideoUrl, opt => opt.Ignore())
                .ForMember(x => x.TrailerUrl, opt => opt.Ignore())
                .ForMember(x => x.ThumbnailImage, opt => opt.Ignore());

            CreateMap<Video, VideoCreateVM>()
                .ReverseMap()
                .ForMember(x => x.VideoUrl, opt => opt.Ignore())
                .ForMember(x => x.TrailerUrl, opt => opt.Ignore())
                .ForMember(x => x.ThumbnailImage, opt => opt.Ignore());
        }
    }
}