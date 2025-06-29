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

        }
    }
}