using AutoMapper;
using FinalProject.ViewModels;

namespace FinalProject.Profiles
{
    public class VideoProfile : Profile
    {
        public VideoProfile()
        {
            CreateMap<Video, VideoGetVM>().ReverseMap();
            CreateMap<Video, VideoCreateVM>().ReverseMap();
            CreateMap<Video, VideoUpdateVM>().ReverseMap();
        }
    }
}