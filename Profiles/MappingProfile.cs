using AutoMapper;
using MVC02.Entities;
using MVC02.ViewModels.Member;

namespace MVC02.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            MemberMapping();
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

    }
}
