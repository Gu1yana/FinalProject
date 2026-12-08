using AutoMapper;
using FinalProject.DataAccesLayer;
using FinalProject.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace FinalProject.Controllers;

public class VideosController : Controller
{
    public readonly AppDbContext _context;
    public readonly IMapper _mapper;
    public VideosController(AppDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

	public async Task<IActionResult> Index()
	{
		var trending = await _context.Videos
			.OrderByDescending(v => v.ViewCount)
			.Take(10)
			.ToListAsync();

		var newReleases = await _context.Videos
			.OrderByDescending(v => v.ReleaseDate)
			.Take(10)
			.ToListAsync();

		var topRated = await _context.Videos
			.OrderByDescending(v => v.Rating)
			.Take(10)
			.ToListAsync();

		var vm = new VideoIndexVM
		{
			TrendingVideos = _mapper.Map<List<VideoGetVM>>(trending),
			NewReleases = _mapper.Map<List<VideoGetVM>>(newReleases),
			TopRatedVideos = _mapper.Map<List<VideoGetVM>>(topRated)
		};

		return View(vm);
	}
	public async Task<IActionResult> Detail(int id)
	{
		var video = await _context.Videos
			.Include(x => x.VideoActors).ThenInclude(x => x.Actor)
			.Include(x => x.VideoTags).ThenInclude(x => x.Tag)
			.Include(x => x.VideoGenres).ThenInclude(x => x.Genre)
			.Include(x => x.Comments).ThenInclude(c => c.AppUser)
			.FirstOrDefaultAsync(x => x.Id == id);

		if (video is null)
			return NotFound();

		// Yalnız root comment-ləri (parent-i olmayanları) seç və reply-ləri nested map et
		var allComments = video.Comments.ToList();
		var rootComments = allComments
			.Where(c => c.ParentCommentId == null)
			.OrderByDescending(c => c.CreatedAt)
			.ToList();

		var commentVMs = _mapper.Map<List<CommentGetVM>>(rootComments);

		// Replies-i doldur
		foreach (var commentVM in commentVMs)
		{
			FillReplies(commentVM, allComments);
		}

		var vm = _mapper.Map<VideoDetailVM>(video);
		vm.Comments = commentVMs;
		vm.AddComment = new AddCommentVM { VideoId = id };

		bool isAuthenticated = User.Identity.IsAuthenticated;
		bool hasActiveSubscription = false;

		if (isAuthenticated)
		{
			string userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
			hasActiveSubscription = await _context.UserSubscriptions
				.AnyAsync(s => s.AppUserId == userId &&
							s.IsPaid &&
							DateTime.UtcNow >= s.StartDate &&
							DateTime.UtcNow <= s.EndDate);
		}
		ViewBag.IsAuthenticated = isAuthenticated;
		ViewBag.HasActiveSubscription = hasActiveSubscription;

		return View(vm);
	}

	// Helper: Replies-i rekursiv doldurmaq üçün
	private void FillReplies(CommentGetVM parentVM, List<Comment> allComments)
	{
		var replies = allComments
			.Where(c => c.ParentCommentId == parentVM.Id)
			.OrderBy(c => c.CreatedAt)
			.ToList();

		parentVM.Replies = _mapper.Map<List<CommentGetVM>>(replies);

		foreach (var reply in parentVM.Replies)
		{
			FillReplies(reply, allComments);
		}
	}

	[HttpPost]
	[Authorize]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> AddComment(AddCommentVM model)
	{
		if (!ModelState.IsValid)
		{
			TempData["CommentError"] = "Daxil edilən məlumatlarda səhv var!";
			return RedirectToAction("Detail", new { id = model.VideoId });
		}

		string userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
		if (userId == null)
			return Unauthorized();

		bool hasActiveSubscription = await _context.UserSubscriptions
			.AnyAsync(s => s.AppUserId == userId &&
						s.IsPaid &&
						DateTime.UtcNow >= s.StartDate &&
						DateTime.UtcNow <= s.EndDate);

		if (!hasActiveSubscription)
			return Forbid();

		var comment = _mapper.Map<Comment>(model);
		comment.AppUserId = userId;
		comment.CreatedAt = DateTime.UtcNow;

		_context.Comments.Add(comment);
		await _context.SaveChangesAsync();

		return RedirectToAction("Detail", new { id = model.VideoId });
	}
}