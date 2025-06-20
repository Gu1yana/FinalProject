using AutoMapper;
using FinalProject.ViewModels;

namespace FinalProject.Profiles;

public class ActorProfile:Profile
{
    public ActorProfile()
    {
        CreateMap<Actor, ActorGetVM>().ReverseMap();
        CreateMap<Actor, ActorCreateVM>().ReverseMap();
        CreateMap<Actor,ActorUpdateVM>().ReverseMap();
        CreateMap<Actor, ActorDetailVM>().ReverseMap();
        CreateMap<VideoActor, ActorDetailVM>()
            .ForMember(x => x.FullName, x => x.MapFrom(x => x.Actor.FullName))
            .ForMember(x => x.RoleName, x => x.MapFrom(x => x.RoleName))
            .ForMember(x => x.ImageUrl, x => x.MapFrom(x => x.Actor.ImageUrl));
    }
}