using AutoMapper;
using FinalProject.ViewModels;

namespace FinalProject.Profiles
{
    public class SubscriptionPlanProfile:Profile
    { 
        public SubscriptionPlanProfile()
        {
            CreateMap<SubscriptionPlanCreateVM, SubscriptionPlan>();
            CreateMap<SubscriptionPlan, SubscriptionPlanGetVM>();
            CreateMap<SubscriptionPlan, SubscriptionPlanUpdateVM>().ReverseMap();
			CreateMap<SubscriptionPlan, UserSubscriptionPaymentVM>()
                .ForMember(dest => dest.PlanId, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.PlanName, opt => opt.MapFrom(src => src.Name));
		}
    }
}