using AutoMapper;
using GymManagement.ViewModels.SessionViewModels;
using MVC02.Entities;
using MVC02.ViewModels.Member;
using MVC02.ViewModels.Membership;
using MVC02.ViewModels.Trainer;

namespace MVC02.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            MemberMapping();
            MembershipMapping();
            TrainerMapping();
            SessionMapping();
        }
       
        private void SessionMapping()
        {
            CreateMap<Session, SessionViewModel>()
                .ForMember(d => d.TrainerName, opt => opt.MapFrom(s => s.Trainer.Name));
            CreateMap<Trainer, TrainerSelectViewModel>();
            CreateMap<Session, UpdateSessionViewModel>();
            CreateMap<CreateSessionViewModel, Session>()
                .ForMember(d => d.Trainer, opt => opt.Ignore());
            CreateMap<UpdateSessionViewModel, Session>()
                .ForMember(d => d.Trainer, opt => opt.Ignore());
        }

        private void MemberMapping()
        {
            CreateMap<Member, MemberViewModel>()
                .ForMember(D => D.Gender, opt => opt.MapFrom(s => s.Gender.ToString()));

            CreateMap<CreateMemberViewModel, Member>()
                .ForMember(m => m.Address, opt => opt.MapFrom(s => new Address
                {
                    BuildingNumber = s.BuildingNumber,
                    Street = s.Street,
                    Country = s.City
                }));

            CreateMap<Member, UpdateMemberViewModel>()
                .ForMember(D => D.BuildingNumber, opt => opt.MapFrom(s => s.Address.BuildingNumber))
                .ForMember(D => D.Street, opt => opt.MapFrom(s => s.Address.Street))
                .ForMember(D => D.City, opt => opt.MapFrom(s => s.Address.Country));

            CreateMap<UpdateMemberViewModel, Member>()
                .ForMember(D => D.Name, opt => opt.Ignore())
                .AfterMap((S, D) =>
                {
                    D.Address.BuildingNumber = S.BuildingNumber;
                    D.Address.Street = S.Street;
                    D.Address.Country = S.City;
                    D.UpdatedAt = DateTime.Now;
                });
        }

        private void MembershipMapping()
        {
            CreateMap<MemberShip, MembershipViewModel>()
                .ForMember(D => D.MemberName, opt => opt.MapFrom(s => s.Member.Name))
                .ForMember(D => D.PlanName, opt => opt.MapFrom(s => s.Plan.Name));

            CreateMap<Member, MemberSelectViewModel>();
            CreateMap<Plan, PlanSelectListViewModel>();
        }

        private void TrainerMapping()
        {
            CreateMap<Trainer, TrainerViewModel>()
                .ForMember(d => d.Address, opt => opt.MapFrom(s =>
                   $"{s.Address.BuildingNumber}, {s.Address.Street}, {s.Address.Country}"))
                .ForMember(d => d.Gender, opt => opt.MapFrom(s => s.Gender.ToString()))
                .ForMember(d => d.Specialties, opt => opt.MapFrom(s => s.Speciality.ToString()))
                .ForMember(d => d.DateOfBirth, opt => opt.MapFrom(s => s.DateOfBirth.ToString()));


            CreateMap<CreateTrainerViewModel, Trainer>()
                .ForMember(d => d.Address, opt => opt.MapFrom(src => new Address
                {
                    BuildingNumber = src.BuildingNumber,
                    Country = src.City,
                    Street = src.Street
                }));


            CreateMap<TrainerToUpdateViewModel, Trainer>()
                .ForMember(d => d.Address, opt => opt.MapFrom(src => new Address
                {
                    BuildingNumber = src.BuildingNumber,
                    Country = src.City,
                    Street = src.Street
                }));


            CreateMap<Trainer, TrainerToUpdateViewModel>()
                .ForMember(d => d.BuildingNumber,
                    o => o.MapFrom(s => s.Address.BuildingNumber))
                .ForMember(d => d.City,
                    o => o.MapFrom(s => s.Address.Country))
                .ForMember(d => d.Street,
                    o => o.MapFrom(s => s.Address.Street));
        }

    }
}
