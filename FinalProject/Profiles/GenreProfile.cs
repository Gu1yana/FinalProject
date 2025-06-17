using AutoMapper;
using FinalProject.ViewModels;

namespace FinalProject.Profiles
{
	public class GenreProfile:Profile
	{
        public GenreProfile()
        {
            CreateMap<Genre, GenreGetVM>()
                .ForMember(x=>x.VideosCount, x=>x.MapFrom(g=>g.VideoGenres!=null ? g.VideoGenres.Count:0))
                .ReverseMap();

            CreateMap<Genre, GenreCreateVM>().ReverseMap();


            CreateMap<Genre, GenreUpdateVM>().ReverseMap();

        }
    }
}