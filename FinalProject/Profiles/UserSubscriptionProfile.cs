using AutoMapper;
using FinalProject.ViewModels;

namespace FinalProject.Profiles
{
	public class UserSubscriptionProfile : Profile
	{

		public UserSubscriptionProfile()
		{
			CreateMap<UserSubscriptionCreateVM, UserSubscription>();
			CreateMap<SubscriptionPlan, UserSubscriptionPaymentVM>();
			CreateMap<UserSubscription, UserSubscriptionGetVM>()
				.ForMember(dest => dest.PlanName, opt => opt.MapFrom(src => src.SubscriptionPlan.Name))
				.ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => src.IsActive));
		}
	}
}