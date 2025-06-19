using AutoMapper;
using FinalProject.ViewModels;

namespace FinalProject.Profiles
{
    public class TagProfile : Profile
    {
        public TagProfile()
        {
            CreateMap<Tag, TagGetVM>().ReverseMap();
            CreateMap<Tag, TagCreateVM>().ReverseMap();


            CreateMap<Tag, TagUpdateVM>().ReverseMap();
        }
    }
}