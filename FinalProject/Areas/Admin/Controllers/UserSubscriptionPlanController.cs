using AutoMapper;
using FinalProject.DataAccesLayer;
using FinalProject.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FinalProject.Areas.Admin.Controllers;
[Area("Admin")]
[Authorize(Roles = "Admin")]
public class UserSubscriptionPlanController : Controller
{
	public readonly AppDbContext _context;
	public readonly IMapper _mapper;

	public UserSubscriptionPlanController(AppDbContext context, IMapper mapper)
	{
		_context = context;
		_mapper = mapper;
	}
	





}
