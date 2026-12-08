using AutoMapper;
using FinalProject.ViewModels;

namespace FinalProject.Profiles
{
    public class CommentProfile:Profile
    {
        public CommentProfile()
        {
            CreateMap<AddCommentVM, Comment>()
               .ForMember(dest => dest.Rating, opt => opt.MapFrom(src => (double)src.Rating))
               .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
               .ForMember(dest => dest.AppUserId, opt => opt.Ignore())
               .ForMember(dest => dest.AppUser, opt => opt.Ignore())
               .ForMember(dest => dest.Video, opt => opt.Ignore());

            CreateMap<Comment, CommentGetVM>()
                .ForMember(dest => dest.FullName, opt => opt.MapFrom(src => src.AppUser.FirstName + " " + src.AppUser.LastName))
                .ForMember(dest => dest.VideoTitle, opt => opt.MapFrom(src => src.Video.Title))
                .ForMember(dest => dest.ParentCommentId, opt => opt.MapFrom(src => src.ParentCommentId))
                .ForMember(dest => dest.Replies, opt => opt.MapFrom(src => src.Replies.OrderBy(r => r.CreatedAt)));
		}
    }
}