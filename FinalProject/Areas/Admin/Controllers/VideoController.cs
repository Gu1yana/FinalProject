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
            .Include(x=>x.VideoGenres).ThenInclude(x=>x.Genre)
            .Include(x=>x.VideoActors).ThenInclude(x=>x.Actor)
            .Include(x=>x.VideoTags).ThenInclude(x=>x.Tag)
            .ToListAsync();
        var vms = _mapper.Map<List<VideoGetVM>>(videos);
        return View(vms);
    }
    public async Task<IActionResult> Create()
    {
        await _setViewBagItemsAsync();
        return View();
    }
    private async Task _setViewBagItemsAsync()
    {
        var genres = await _context.Genres.ToListAsync();
        var actors = await _context.Actors.ToListAsync();
        var tags = await _context.Tags.ToListAsync();

        ViewBag.Genres = _mapper.Map<List<GenreGetVM>>(genres);
        ViewBag.Tags = _mapper.Map<List<TagGetVM>>(tags);
        ViewBag.Actors = _mapper.Map<List<ActorGetVM>>(actors);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(VideoCreateVM vm, string DurationString)
    {
        if (TimeSpan.TryParse(DurationString, out var duration))
        {
            vm.Duration = duration;
        }
        else
        {
            ModelState.AddModelError("Duration", "Duration is not valid.");
        }

        #region Validations
        if (!ModelState.IsValid)
        {
            await _setViewBagItemsAsync();
            return View(vm);
        }
        foreach (var genreId in vm.GenreIds)
        {
            if (!await _context.Genres.AnyAsync(g => g.Id == genreId))
            {
                ModelState.AddModelError("GenreIds", $"Genre with ID {genreId} does not exist");
                await _setViewBagItemsAsync();
                return View(vm);
            }
        }
        foreach (var tagId in vm.TagIds)
        {
            if (!await _context.Tags.AnyAsync(t => t.Id == tagId))
            {
                ModelState.AddModelError("TagIds", $"Tag with ID {tagId} does not exist");
                await _setViewBagItemsAsync();
                return View(vm);
            }
        }
        foreach (var actorId in vm.ActorIds)
        {
            if (!await _context.Actors.AnyAsync(a => a.Id == actorId))
            {
                ModelState.AddModelError("ActorIds", $"Actor with ID {actorId} does not exist");
                await _setViewBagItemsAsync();
                return View(vm);
            }
        }
        if (!vm.ThumbnailImageFile.CheckSize(2))
        {
            ModelState.AddModelError("ThumbnailImageFile", "Thumbnail image size must be less than 2 MB");
            await _setViewBagItemsAsync();
            return View(vm);
        }
        if (!vm.ThumbnailImageFile.CheckType("image"))
        {
            ModelState.AddModelError("ThumbnailImageFile", "Thumbnail must be an image");
            await _setViewBagItemsAsync();
            return View(vm);
        }
        #endregion

        var video = _mapper.Map<Video>(vm);

        foreach (var genreId in vm.GenreIds)
            video.VideoGenres.Add(new VideoGenre { GenreId = genreId, Video = video });

        foreach (var tagId in vm.TagIds)
            video.VideoTags.Add(new VideoTag { TagId = tagId, Video = video });

        for (int i = 0; i < vm.ActorIds.Count; i++)
        {
            var actorId = vm.ActorIds[i];
            var roleName = vm.ActorRoleNames.ElementAtOrDefault(i);

            if (string.IsNullOrWhiteSpace(roleName))
            {
                ModelState.AddModelError($"ActorRoleNames[{i}]", "Role name is required for each actor.");
                await _setViewBagItemsAsync();
                return View(vm);
            }

            video.VideoActors.Add(new VideoActor
            {
                ActorId = actorId,
                Video = video,
                RoleName = roleName
            });
        }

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
    public async Task<IActionResult> Update(int id)
    {
        var video = await _context.Videos
            .Include(x => x.VideoGenres)
            .Include(x => x.VideoActors)
            .Include(x => x.VideoTags)
            .FirstOrDefaultAsync(x => x.Id == id);
        if (video is null) return NotFound();
        var vm = _mapper.Map<VideoUpdateVM>(video);
        await _setViewBagItemsAsync();
        return View(vm);
    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(int id, VideoUpdateVM vm,string DurationString)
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
        }

        #region Validations
        if (!ModelState.IsValid)
        {
            await _setViewBagItemsAsync();
            return View(vm);
        }

        foreach (var genreId in vm.GenreIds)
            if (!await _context.Genres.AnyAsync(g => g.Id == genreId))
            {
                ModelState.AddModelError("GenreIds", $"Genre with ID {genreId} does not exist");
                await _setViewBagItemsAsync();
                return View(vm);
            }

        foreach (var tagId in vm.TagIds)
            if (!await _context.Tags.AnyAsync(t => t.Id == tagId))
            {
                ModelState.AddModelError("TagIds", $"Tag with ID {tagId} does not exist");
                await _setViewBagItemsAsync();
                return View(vm);
            }

        foreach (var actorId in vm.ActorIds)
            if (!await _context.Actors.AnyAsync(a => a.Id == actorId))
            {
                ModelState.AddModelError("ActorIds", $"Actor with ID {actorId} does not exist");
                await _setViewBagItemsAsync();
                return View(vm);
            }

        if (vm.ThumbnailImageFile != null)
        {
            if (!vm.ThumbnailImageFile.CheckSize(2))
            {
                ModelState.AddModelError("ThumbnailImageFile", "Thumbnail image size must be less than 2 MB");
                await _setViewBagItemsAsync();
                return View(vm);
            }
            if (!vm.ThumbnailImageFile.CheckType("image"))
            {
                ModelState.AddModelError("ThumbnailImageFile", "Thumbnail must be an image");
                await _setViewBagItemsAsync();
                return View(vm);
            }
        }
        #endregion

        _mapper.Map(vm, video);

        if (vm.Duration.HasValue)
            video.Duration = vm.Duration.Value;

        #region Update VideoGenres
        var existingGenreIds = video.VideoGenres.Select(x => x.GenreId).ToList();

        var genresToRemove = video.VideoGenres.Where(x => !vm.GenreIds.Contains(x.GenreId)).ToList();
        foreach (var vg in genresToRemove)
            video.VideoGenres.Remove(vg);

        var genresToAdd = vm.GenreIds.Except(existingGenreIds).ToList();
        foreach (var genreId in genresToAdd)
            video.VideoGenres.Add(new VideoGenre { GenreId = genreId, VideoId = video.Id });
        #endregion

        #region Update VideoTags
        var existingTagIds = video.VideoTags.Select(x => x.TagId).ToList();

        var tagsToRemove = video.VideoTags.Where(x => !vm.TagIds.Contains(x.TagId)).ToList();
        foreach (var vt in tagsToRemove)
            video.VideoTags.Remove(vt);

        var tagsToAdd = vm.TagIds.Except(existingTagIds).ToList();
        foreach (var tagId in tagsToAdd)
            video.VideoTags.Add(new VideoTag { TagId = tagId, VideoId = video.Id });
        #endregion

        #region Update VideoActors
        var existingActorIds = video.VideoActors.Select(x => x.ActorId).ToList();

        var actorsToRemove = video.VideoActors.Where(x => !vm.ActorIds.Contains(x.ActorId)).ToList();
        foreach (var va in actorsToRemove)
            video.VideoActors.Remove(va);

        var actorsToAdd = vm.ActorIds.Except(existingActorIds).ToList();
        foreach (var actorId in actorsToAdd)
            video.VideoActors.Add(new VideoActor { ActorId = actorId, VideoId = video.Id });
        #endregion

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
}