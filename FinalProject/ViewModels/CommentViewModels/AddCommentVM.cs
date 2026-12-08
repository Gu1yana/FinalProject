namespace FinalProject.ViewModels;

public class AddCommentVM
{
    public int VideoId { get; set; }
    public string Text { get; set; } = null!;
    public int Rating { get; set; }
	public int? ParentCommentId { get; set; } 

}