namespace FinalProject.ViewModels
{
    public class HomeVM
    {
        public List<GenreGetVM> Genres { get; set; }
        public List<ActorGetVM> Actors { get; set; }
        public List<TagGetVM> Tags { get; set; }
        public List<CommentGetVM> Comments { get; set; }
        public List<VideoDetailVM> Video { get; set; }
        public List<VideoGetVM> Videos { get; set; }
    }
}