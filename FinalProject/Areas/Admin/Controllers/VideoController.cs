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
            .IgnoreQueryFilters() 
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
        try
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
            foreach (var genre in vm.Genres.Where(g => g.IsSelected))
            {
                if (!await _context.Genres.AnyAsync(g => g.Id == genre.Id))
                {
                    ModelState.AddModelError("Genres", $"Genre with ID {genre.Id} does not exist");
                }
            }
            foreach (var tag in vm.Tags.Where(t => t.IsSelected))
            {
                if (!await _context.Tags.AnyAsync(tg => tg.Id == tag.Id))
                {
                    ModelState.AddModelError("Tags", $"Tag with ID {tag.Id} does not exist");
                }
            }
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
            foreach (var genre in vm.Genres.Where(g => g.IsSelected))
            {
                video.VideoGenres.Add(new VideoGenre
                {
                    GenreId = genre.Id,
                    Video = video
                });
            }
            foreach (var tag in vm.Tags.Where(t => t.IsSelected))
            {
                video.VideoTags.Add(new VideoTag
                {
                    TagId = tag.Id,
                    Video = video
                });
            }
            foreach (var actor in vm.Actors.Where(a => a.IsSelected))
            {
                video.VideoActors.Add(new VideoActor
                {
                    ActorId = actor.Id,
                    Video = video,
                    RoleName = actor.RoleName!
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

        catch (Exception ex)
        {
            ViewBag.Error = ex.ToString();
            vm = await _prepareVMAsync(vm);
            return View(vm);
        }
    }
    private async Task<VideoCreateVM> _prepareVMAsync(VideoCreateVM vm)
    {
        // Genres
        var allGenres = await _context.Genres
            .Select(g => new SelectableItemVM
            {
                Id = g.Id,
                DisplayName = g.Name,
                IsSelected = false
            }).ToListAsync();

        if (vm.Genres != null)
        {
            foreach (var genre in allGenres)
            {
                if (vm.Genres.Any(x => x.Id == genre.Id && x.IsSelected))
                    genre.IsSelected = true;
            }
        }
        vm.Genres = allGenres;

        // Tags
        var allTags = await _context.Tags
            .Select(t => new SelectableItemVM
            {
                Id = t.Id,
                DisplayName = t.Name,
                IsSelected = false
            }).ToListAsync();

        if (vm.Tags != null)
        {
            foreach (var tag in allTags)
            {
                if (vm.Tags.Any(x => x.Id == tag.Id && x.IsSelected))
                    tag.IsSelected = true;
            }
        }
        vm.Tags = allTags;

        // Actors
        var allActors = await _context.Actors
            .Select(a => new SelectableItemVM
            {
                Id = a.Id,
                DisplayName = a.FullName,
                IsSelected = false,
                RoleName = null
            }).ToListAsync();

        if (vm.Actors != null)
        {
            foreach (var actor in allActors)
            {
                var matched = vm.Actors.FirstOrDefault(x => x.Id == actor.Id);
                if (matched != null && matched.IsSelected)
                {
                    actor.IsSelected = true;
                    actor.RoleName = matched.RoleName;
                }
            }
        }
        vm.Actors = allActors;

        return vm;
    }
    //private async Task FillLists(VideoUpdateVM vm, Video? video)
    //{
    //    // Bütün seçim siyahılarını yenilə
    //    vm.AllGenres = await _context.Genres.ToListAsync();
    //    vm.AllTags = await _context.Tags.ToListAsync();
    //    vm.AllActors = await _context.Actors.ToListAsync();

    //    // Actors siyahısını doldur - POST zamanı seçilmişlər qorunur
    //    var selectedActors = (vm.Actors ?? new List<SelectableItemVM>())
    //                    .Where(a => a.IsSelected)
    //                    .Select(a => new { a.Id, a.RoleName })
    //                    .ToList();

    //    vm.Actors = vm.AllActors.Select(actor => new SelectableItemVM
    //    {
    //        Id = actor.Id,
    //        DisplayName = actor.FullName,
    //        IsSelected = selectedActors.Any(a => a.Id == actor.Id),
    //        RoleName = selectedActors.FirstOrDefault(a => a.Id == actor.Id)?.RoleName
    //    }).ToList();
    //}
    //public async Task<IActionResult> Update(int id)
    //{
    //    var video = await _context.Videos
    //        .Include(x => x.VideoGenres).ThenInclude(vg => vg.Genre)
    //        .Include(x => x.VideoTags).ThenInclude(vt => vt.Tag)
    //        .Include(x => x.VideoActors).ThenInclude(va => va.Actor)
    //        .FirstOrDefaultAsync(x => x.Id == id);

    //    if (video == null) return NotFound();

    //    var vm = _mapper.Map<VideoUpdateVM>(video);

    //    vm.GenreIds = video.VideoGenres.Select(g => g.GenreId).ToList();
    //    vm.TagIds = video.VideoTags.Select(t => t.TagId).ToList();

    //    var selectedActorIds = video.VideoActors.Select(va => va.ActorId).ToHashSet();
    //    vm.Actors = video.VideoActors.Select(va => new SelectableItemVM
    //    {
    //        Id = va.ActorId,
    //        DisplayName = va.Actor.FullName,
    //        IsSelected = true,
    //        RoleName = va.RoleName
    //    }).ToList();

    //    await FillLists(vm, video);

    //    vm.CurrentThumbnailImage = video.ThumbnailImage;
    //    vm.CurrentVideoUrl = video.VideoUrl;
    //    vm.CurrentTrailerUrl = video.TrailerUrl ?? "";

    //    return View(vm);
    //}
    //[HttpPost]
    //[ValidateAntiForgeryToken]
    //public async Task<IActionResult> Update(int id, VideoUpdateVM vm)
    //{
    //    if (id != vm.Id) return BadRequest();

    //    var video = await _context.Videos
    //        .Include(v => v.VideoGenres)
    //        .Include(v => v.VideoTags)
    //        .Include(v => v.VideoActors)
    //        .FirstOrDefaultAsync(v => v.Id == id);

    //    if (video == null) return NotFound();

    //    if (!ModelState.IsValid)
    //    {
    //        await FillLists(vm, video);

    //        var vi = await _context.Videos.AsNoTracking().FirstOrDefaultAsync(x => x.Id == vm.Id);
    //        vm.CurrentThumbnailImage = vi?.ThumbnailImage;
    //        vm.CurrentVideoUrl = vi?.VideoUrl;
    //        vm.CurrentTrailerUrl = vi?.TrailerUrl;
    //        return View(vm);
    //    }

    //    _mapper.Map(vm, video);

    //    video.VideoGenres.Clear();
    //    foreach (var genreId in vm.GenreIds)
    //        video.VideoGenres.Add(new VideoGenre { GenreId = genreId, VideoId = video.Id });

    //    video.VideoTags.Clear();
    //    foreach (var tagId in vm.TagIds)
    //        video.VideoTags.Add(new VideoTag { TagId = tagId, VideoId = video.Id });

    //    video.VideoActors.Clear();
    //    foreach (var actor in vm.Actors.Where(a => a.IsSelected))
    //        video.VideoActors.Add(new VideoActor
    //        {
    //            ActorId = actor.Id,
    //            VideoId = video.Id,
    //            RoleName = actor.RoleName ?? ""
    //        });

    //    if (vm.ThumbnailImageFile != null)
    //    {
    //        if (!string.IsNullOrEmpty(video.ThumbnailImage))
    //            await _cloudinaryService.FileDeleteAsync(video.ThumbnailImage);

    //        video.ThumbnailImage = await _cloudinaryService.FileCreateAsync(vm.ThumbnailImageFile);
    //    }

    //    if (vm.VideoFile != null)
    //    {
    //        if (!string.IsNullOrEmpty(video.VideoUrl))
    //            await _cloudinaryService.FileDeleteAsync(video.VideoUrl);

    //        video.VideoUrl = await _cloudinaryService.FileCreateAsync(vm.VideoFile);
    //    }

    //    if (vm.TrailerFile != null)
    //    {
    //        if (!string.IsNullOrEmpty(video.TrailerUrl))
    //            await _cloudinaryService.FileDeleteAsync(video.TrailerUrl);

    //        video.TrailerUrl = await _cloudinaryService.FileCreateAsync(vm.TrailerFile);
    //    }

    //    await _context.SaveChangesAsync();
    //    return RedirectToAction(nameof(Index));
    //}

    private async Task FillLists(VideoUpdateVM vm, Video? video)    
    {
        // Bütün seçim siyahılarını yenilə
        vm.AllGenres = await _context.Genres.ToListAsync();
        vm.AllTags = await _context.Tags.ToListAsync();
        vm.AllActors = await _context.Actors.ToListAsync();

        // Actors siyahısını doldur - POST zamanı seçilmişlər qorunur
        var selectedActors = (vm.Actors ?? new List<SelectableItemVM>())
                        .Where(a => a.IsSelected)
                        .Select(a => new { a.Id, a.RoleName })
                        .ToList();

        vm.Actors = vm.AllActors.Select(actor => new SelectableItemVM
        {
            Id = actor.Id,
            DisplayName = actor.FullName,
            IsSelected = selectedActors.Any(a => a.Id == actor.Id),
            RoleName = selectedActors.FirstOrDefault(a => a.Id == actor.Id)?.RoleName
        }).ToList();
    }
    public async Task<IActionResult> Update(int id)
    {
        var video = await _context.Videos
            .Include(x => x.VideoGenres).ThenInclude(vg => vg.Genre)
            .Include(x => x.VideoTags).ThenInclude(vt => vt.Tag)
            .Include(x => x.VideoActors).ThenInclude(va => va.Actor)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (video == null) return NotFound();

        var vm = _mapper.Map<VideoUpdateVM>(video);

        vm.GenreIds = video.VideoGenres.Select(g => g.GenreId).ToList();
        vm.TagIds = video.VideoTags.Select(t => t.TagId).ToList();

        var selectedActorIds = video.VideoActors.Select(va => va.ActorId).ToHashSet();
        vm.Actors = video.VideoActors.Select(va => new SelectableItemVM
        {
            Id = va.ActorId,
            DisplayName = va.Actor.FullName,
            IsSelected = true,
            RoleName = va.RoleName
        }).ToList();

        await FillLists(vm, video);

        vm.CurrentThumbnailImage = video.ThumbnailImage;
        vm.CurrentVideoUrl = video.VideoUrl;
        vm.CurrentTrailerUrl = video.TrailerUrl ?? "";

        return View(vm);
    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(int id, VideoUpdateVM vm)
    {
        if (id != vm.Id) return BadRequest();

        var video = await _context.Videos
            .Include(v => v.VideoGenres)
            .Include(v => v.VideoTags)
            .Include(v => v.VideoActors)
            .FirstOrDefaultAsync(v => v.Id == id);

        if (video == null) return NotFound();

        if (!ModelState.IsValid)
        {
            await FillLists(vm, video);

            var vi = await _context.Videos.AsNoTracking().FirstOrDefaultAsync(x => x.Id == vm.Id);
            vm.CurrentThumbnailImage = vi?.ThumbnailImage;
            vm.CurrentVideoUrl = vi?.VideoUrl;
            vm.CurrentTrailerUrl = vi?.TrailerUrl;
            return View(vm);
        }

        _mapper.Map(vm, video);
        _context.VideoGenres.RemoveRange(video.VideoGenres.ToList());
        _context.VideoTags.RemoveRange(video.VideoTags.ToList());
        _context.VideoActors.RemoveRange(video.VideoActors.ToList());
        await _context.SaveChangesAsync();

        foreach (var genreId in vm.GenreIds)
            _context.VideoGenres.Add(new VideoGenre { GenreId = genreId, VideoId = video.Id });

        foreach (var tagId in vm.TagIds)
            _context.VideoTags.Add(new VideoTag { TagId = tagId, VideoId = video.Id });

        foreach (var actor in vm.Actors.Where(a => a.IsSelected))
            _context.VideoActors.Add(new VideoActor
            {
                ActorId = actor.Id,
                VideoId = video.Id,
                RoleName = actor.RoleName ?? ""
            });
        await _context.SaveChangesAsync();
        if (vm.ThumbnailImageFile != null)
        {
            if (!string.IsNullOrEmpty(video.ThumbnailImage))
                await _cloudinaryService.FileDeleteAsync(video.ThumbnailImage);

            video.ThumbnailImage = await _cloudinaryService.FileCreateAsync(vm.ThumbnailImageFile);
        }

        if (vm.VideoFile != null)
        {
            if (!string.IsNullOrEmpty(video.VideoUrl))
                await _cloudinaryService.FileDeleteAsync(video.VideoUrl);

            video.VideoUrl = await _cloudinaryService.FileCreateAsync(vm.VideoFile);
        }

        if (vm.TrailerFile != null)
        {
            if (!string.IsNullOrEmpty(video.TrailerUrl))
                await _cloudinaryService.FileDeleteAsync(video.TrailerUrl);

            video.TrailerUrl = await _cloudinaryService.FileCreateAsync(vm.TrailerFile);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
    public async Task<IActionResult> Detail(int id)
    {
        var video = await _context.Videos
       .Include(v => v.VideoGenres).ThenInclude(vg => vg.Genre)
       .Include(v => v.VideoTags).ThenInclude(vt => vt.Tag)
       .Include(v => v.VideoActors).ThenInclude(va => va.Actor)
       .Include(v => v.Comments).ThenInclude(vc => vc.AppUser)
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