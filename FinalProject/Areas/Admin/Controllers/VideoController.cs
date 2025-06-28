using AutoMapper;
using CloudinaryDotNet;
using FinalProject.DataAccesLayer;
using FinalProject.Helpers;
using FinalProject.Services;
using FinalProject.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FinalProject.Areas.Admin.Controllers;
[Area("Admin")]
[Authorize(Roles = "Admin")]
public class VideoController : Controller
{
    public readonly AppDbContext _context;
    public readonly IMapper _mapper;
    public readonly CloudinaryService _cloudinaryService;
    public VideoController(AppDbContext context, IMapper mapper, CloudinaryService cloudinaryServices)
    {
        _context = context;
        _mapper = mapper;
        _cloudinaryService = cloudinaryServices;
    }
    public async Task<IActionResult> Index()
    {
        var videos = await _context.Videos
            .IgnoreQueryFilters() // soft delete edilmişləri də göstərmək üçün
            .Include(x => x.VideoGenres).ThenInclude(x => x.Genre)
            .Include(x => x.VideoActors).ThenInclude(x => x.Actor)
            .Include(x => x.VideoTags).ThenInclude(x => x.Tag)
            .ToListAsync();

        var vms = _mapper.Map<List<VideoGetVM>>(videos);
        return View(vms);
    }
    public async Task<IActionResult> Create()
    {
        var vm = new VideoCreateVM
        {
            Actors = await _context.Actors
             .Select(a => new SelectableItemVM
             {
                 Id = a.Id,
                 DisplayName = a.FullName
             }).ToListAsync(),
            Genres = await _context.Genres
             .Select(g => new SelectableItemVM
             {
                 Id = g.Id,
                 DisplayName = g.Name
             }).ToListAsync(),
            Tags = await _context.Tags
             .Select(t => new SelectableItemVM
             {
                 Id = t.Id,
                 DisplayName = t.Name
             }).ToListAsync()
        };

        return View(vm);
    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(VideoCreateVM vm, string DurationString)
    {
        if (!ModelState.IsValid)
        {
            vm = await _prepareVMAsync(vm);
            return View(vm);
        }
        if (TimeSpan.TryParse(DurationString, out var duration))
        {
            vm.Duration = duration;
        }
        else
        {
            ModelState.AddModelError("Duration", "Duration is not valid.");
        }

        #region Validations
        // Thumbnail yoxlamaları
        if (vm.ThumbnailImageFile is not null)
        {
            if (!vm.ThumbnailImageFile.CheckSize(2))
            {
                ModelState.AddModelError("ThumbnailImageFile", "Thumbnail image size must be less than 2 MB");
            }
            if (!vm.ThumbnailImageFile.CheckType("image"))
            {
                ModelState.AddModelError("ThumbnailImageFile", "Thumbnail must be an image");
            }
        }

        // Seçilmiş janrların mövcudluğunu yoxla
        foreach (var genre in vm.Genres.Where(g => g.IsSelected))
        {
            if (!await _context.Genres.AnyAsync(g => g.Id == genre.Id))
            {
                ModelState.AddModelError("Genres", $"Genre with ID {genre.Id} does not exist");
            }
        }

        // Seçilmiş tag-lərin mövcudluğunu yoxla
        foreach (var tag in vm.Tags.Where(t => t.IsSelected))
        {
            if (!await _context.Tags.AnyAsync(tg => tg.Id == tag.Id))
            {
                ModelState.AddModelError("Tags", $"Tag with ID {tag.Id} does not exist");
            }
        }

        // Seçilmiş aktyorların və onların rolu olub olmadığını yoxla
        foreach (var actor in vm.Actors.Where(a => a.IsSelected))
        {
            if (!await _context.Actors.AnyAsync(a => a.Id == actor.Id))
            {
                ModelState.AddModelError("Actors", $"Actor with ID {actor.Id} does not exist");
            }
            if (string.IsNullOrWhiteSpace(actor.RoleName))
            {
                ModelState.AddModelError($"Actors[{actor.Id}].RoleName", $"Role name is required for actor {actor.DisplayName}.");
            }
        }

        if (!ModelState.IsValid)
        {
            vm = await _prepareVMAsync(vm);
            return View(vm);
        }
        #endregion

        var video = _mapper.Map<Video>(vm);

        // Genres
        foreach (var genre in vm.Genres.Where(g => g.IsSelected))
        {
            video.VideoGenres.Add(new VideoGenre
            {
                GenreId = genre.Id,
                Video = video
            });
        }

        // Tags
        foreach (var tag in vm.Tags.Where(t => t.IsSelected))
        {
            video.VideoTags.Add(new VideoTag
            {
                TagId = tag.Id,
                Video = video
            });
        }

        // Actors
        foreach (var actor in vm.Actors.Where(a => a.IsSelected))
        {
            video.VideoActors.Add(new VideoActor
            {
                ActorId = actor.Id,
                Video = video,
                RoleName = actor.RoleName!
            });
        }

        // Upload files
        if (vm.ThumbnailImageFile != null)
            video.ThumbnailImage = await _cloudinaryService.FileCreateAsync(vm.ThumbnailImageFile);
        if (vm.VideoFile != null)
            video.VideoUrl = await _cloudinaryService.FileCreateAsync(vm.VideoFile);
        if (vm.TrailerFile != null)
            video.TrailerUrl = await _cloudinaryService.FileCreateAsync(vm.TrailerFile);

        await _context.Videos.AddAsync(video);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }
    private async Task<VideoCreateVM> _prepareVMAsync(VideoCreateVM vm)
    {
        vm.Genres = await _context.Genres
            .Select(g => new SelectableItemVM
            {
                Id = g.Id,
                DisplayName = g.Name,
                IsSelected = vm.Genres.Any(x => x.Id == g.Id && x.IsSelected)
            }).ToListAsync();

        vm.Tags = await _context.Tags
            .Select(t => new SelectableItemVM
            {
                Id = t.Id,
                DisplayName = t.Name,
                IsSelected = vm.Tags.Any(x => x.Id == t.Id && x.IsSelected)
            }).ToListAsync();

        vm.Actors = await _context.Actors
            .Select(a => new SelectableItemVM
            {
                Id = a.Id,
                DisplayName = a.FullName,
                IsSelected = vm.Actors.Any(x => x.Id == a.Id && x.IsSelected),
                RoleName = vm.Actors.FirstOrDefault(x => x.Id == a.Id)!.RoleName
            }).ToListAsync();

        return vm;
    }
	private async Task<VideoUpdateVM> PrepareUpdateVMAsync(VideoUpdateVM vm)
	{
		var allGenres = await _context.Genres.ToListAsync();
		var allTags = await _context.Tags.ToListAsync();
		var allActors = await _context.Actors.ToListAsync();

		vm.GenreIds = vm.GenreIds ?? new List<int>();
		vm.TagIds = vm.TagIds ?? new List<int>();
		vm.ActorIds = vm.ActorIds ?? new List<int>();

		vm.GenreIds = allGenres.Where(g => vm.GenreIds.Contains(g.Id)).Select(g => g.Id).ToList();
		vm.TagIds = allTags.Where(t => vm.TagIds.Contains(t.Id)).Select(t => t.Id).ToList();
		vm.ActorIds = allActors.Where(a => vm.ActorIds.Contains(a.Id)).Select(a => a.Id).ToList();

		return vm;
	}
    public async Task<IActionResult> Update(int id)
    {
        var video = await _context.Videos
            .Include(x => x.VideoGenres)
            .Include(x => x.VideoTags)
            .Include(x => x.VideoActors)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (video is null) return NotFound();

        var vm = _mapper.Map<VideoUpdateVM>(video);

        vm.AllGenres = await _context.Genres.ToListAsync();
        vm.AllTags = await _context.Tags.ToListAsync();
        vm.AllActors = await _context.Actors.ToListAsync();

        vm.GenreIds = video.VideoGenres.Select(g => g.GenreId).ToList();
        vm.TagIds = video.VideoTags.Select(t => t.TagId).ToList();

        // Burada Actors listini SelectableItemVM tipində hazırlayırıq
        vm.Actors = vm.AllActors.Select(actor =>
        {
            var videoActor = video.VideoActors.FirstOrDefault(va => va.ActorId == actor.Id);
            return new SelectableItemVM
            {
                Id = actor.Id,
                DisplayName = actor.FullName,
                IsSelected = videoActor != null,
                RoleName = videoActor?.RoleName
            };
        }).ToList();

        return View(vm);
    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(int id, VideoUpdateVM vm, string DurationString)
    {
        if (id != vm.Id)
            return BadRequest();

        var video = await _context.Videos
            .Include(v => v.VideoGenres)
            .Include(v => v.VideoTags)
            .Include(v => v.VideoActors)
            .FirstOrDefaultAsync(v => v.Id == id);

        if (video == null)
            return NotFound();

        if (!string.IsNullOrEmpty(DurationString) && TimeSpan.TryParse(DurationString, out var duration))
        {
            vm.Duration = duration;
        }
        else if (!string.IsNullOrEmpty(DurationString))
        {
            ModelState.AddModelError("Duration", "Duration is not valid.");
            return View(vm);
        }

		#region Validations
		if (!ModelState.IsValid)
		{
			vm = await PrepareUpdateVMAsync(vm);
			return View(vm);
		}

		foreach (var genreId in vm.GenreIds)
			if (!await _context.Genres.AnyAsync(g => g.Id == genreId))
			{
				ModelState.AddModelError("GenreIds", $"Genre with ID {genreId} does not exist.");
				vm = await PrepareUpdateVMAsync(vm);
				return View(vm);
			}

		foreach (var tagId in vm.TagIds)
			if (!await _context.Tags.AnyAsync(t => t.Id == tagId))
			{
				ModelState.AddModelError("TagIds", $"Tag with ID {tagId} does not exist.");
				vm = await PrepareUpdateVMAsync(vm);
				return View(vm);
			}

		foreach (var actorId in vm.ActorIds)
			if (!await _context.Actors.AnyAsync(a => a.Id == actorId))
			{
				ModelState.AddModelError("ActorIds", $"Actor with ID {actorId} does not exist.");
				vm = await PrepareUpdateVMAsync(vm);
				return View(vm);
			}

		if (vm.ThumbnailImageFile != null)
		{
			if (!vm.ThumbnailImageFile.CheckSize(2))
			{
				ModelState.AddModelError("ThumbnailImageFile", "Thumbnail image size must be less than 2 MB");
				vm = await PrepareUpdateVMAsync(vm);
				return View(vm);
			}

			if (!vm.ThumbnailImageFile.CheckType("image"))
			{
				ModelState.AddModelError("ThumbnailImageFile", "Thumbnail must be an image.");
				vm = await PrepareUpdateVMAsync(vm);
				return View(vm);
			}
		}
		#endregion

		_mapper.Map(vm, video);

        if (vm.Duration.HasValue)
            video.Duration = vm.Duration.Value;

        #region Update VideoGenres
        video.VideoGenres.Clear();

        foreach (var genreId in vm.GenreIds)
        {
            video.VideoGenres.Add(new VideoGenre
            {
                GenreId = genreId,
                VideoId = video.Id
            });
        }
        #endregion

        #region Update VideoTags
        video.VideoTags.Clear();

        foreach (var tagId in vm.TagIds)
        {
            video.VideoTags.Add(new VideoTag
            {
                TagId = tagId,
                VideoId = video.Id
            });
        }
        #endregion


        // Remove all previous actors and add updated ones with RoleName
        video.VideoActors.Clear();

        foreach (var actor in vm.Actors.Where(a => a.IsSelected))
        {
            video.VideoActors.Add(new VideoActor
            {
                ActorId = actor.Id,
                VideoId = video.Id,
                RoleName = actor.RoleName ?? ""
            });
        }
        #region Upload New Files (Optional)
        if (vm.ThumbnailImageFile != null)
            video.ThumbnailImage = await _cloudinaryService.FileCreateAsync(vm.ThumbnailImageFile);

        if (vm.VideoFile != null)
            video.VideoUrl = await _cloudinaryService.FileCreateAsync(vm.VideoFile);

        if (vm.TrailerFile != null)
            video.TrailerUrl = await _cloudinaryService.FileCreateAsync(vm.TrailerFile);
        #endregion

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
    public async Task<IActionResult> Detail(int id)
    {
        var video = await _context.Videos
       .Include(v => v.VideoGenres).ThenInclude(vg => vg.Genre)
       .Include(v => v.VideoTags).ThenInclude(vt => vt.Tag)
       .Include(v => v.VideoActors).ThenInclude(va => va.Actor)
       .Include(v => v.Comments).ThenInclude(vc=>vc.AppUser)
       .FirstOrDefaultAsync(v => v.Id == id);

        if (video == null)
            return NotFound();

        var vm = _mapper.Map<VideoDetailVM>(video);
        return View(vm);
    }
    public async Task<IActionResult> Delete(int id)
    {
        var video = await _context.Videos.FindAsync(id);
        if (video is null) return NotFound();

        video.IsDeleted = true;
        video.DeletedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Restore(int id)
    {
        var video = await _context.Videos.IgnoreQueryFilters().FirstOrDefaultAsync(x => x.Id == id);
        if (video is null) return NotFound();

        video.IsDeleted = false;
        video.DeletedAt = null;

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}