using AutoMapper;
using MVC02.Entities;
using MVC02.Repositories.Interfaces;
using MVC02.Services.Interfaces;
using MVC02.ViewModels.Member;

namespace MVC02.Services.Classes
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository memberRepo;
        private readonly IMapper mapper;
        private readonly IGenericRepository<MemberShip> membershipRepo;
        private readonly IAttachmentService attachmentService;

        //Inject MemberRepository
        public MemberService(IMemberRepository memberRepo,
                             IMapper mapper,
                             IGenericRepository<MemberShip> membershipRepo,
                             IAttachmentService attachmentService)
        {
            this.memberRepo = memberRepo;
            this.mapper = mapper;
            this.membershipRepo = membershipRepo;
            this.attachmentService = attachmentService;
        }


        public async Task<IEnumerable<MemberViewModel>> GetAllMemberAsync(CancellationToken ct = default)
        {
            var members = await memberRepo.GetAllAsync(ct);

            //Member -> MemberViewModel
            var memberVM = mapper.Map<IEnumerable<MemberViewModel>>(members);

            return memberVM;
        }

        public async Task<MemberDetailsViewModel?> GetMemberDetailsAsync(int id, CancellationToken ct = default)
        {
            var member = await memberRepo.GetByIdAsync(id, ct);
            if (member == null) return null;

            //Member -> MemberDetailsViewModel
            var memberVM = new MemberDetailsViewModel()
            {
                Id = member.Id,
                Name = member.Name,
                Email = member.Email,
                Phone = member.Phone,
                Gender = member.Gender.ToString(),
                DateOfBirth = member.DateOfBirth.ToString(),
                Address = $"{member.Address.BuildingNumber} - {member.Address.Street} - {member.Address.Country}",
            };

            return memberVM;
        }

        public async Task<bool> AddAsync(CreateMemberViewModel createMember, CancellationToken ct = default)
        {
            //Check Email Or Phone Exist Or Not
            if (await memberRepo.AnyAsync(m => m.Email == createMember.Email, ct))
                return false;

            if (await memberRepo.AnyAsync(m => m.Phone == createMember.Phone, ct))
                return false;

            //Create Member
            //CreateMemberViewModel -> Member

            //Upload member photo
            var stream = createMember.PhotoFile.OpenReadStream();
            var photo = await attachmentService.UploadAsync(stream, createMember.PhotoFile.FileName, "MembersPhoto");


            var member = mapper.Map<Member>(createMember);
            member.Photo = photo;


            var result = await memberRepo.AddAsync(member, ct) > 0;

            if (result == false)
            {
                attachmentService.Delete(member.Photo, "MembersPhoto");
            }
            return result;
        }

        public async Task<UpdateMemberViewModel?> GetMemberToUpdateAsync(int id, CancellationToken ct = default)
        {
            var member = await memberRepo.GetFirstOrDefault(M => M.Id == id, ct);
            if(member is null) return null;

            //Member -> UpdateMemberViewModel
            var memberVM = mapper.Map<UpdateMemberViewModel>(member);

            return memberVM;
        }

        public async Task<bool> UpdateMemberAsync(int id, UpdateMemberViewModel updatedMember, CancellationToken ct = default)
        {
            var member = await memberRepo.GetFirstOrDefault(M => M.Id == id, ct:ct);
            if(member is null) return false;

            //Check Email Or Phone Unique
            if (await memberRepo.AnyAsync(M => M.Email == updatedMember.Email && M.Id != id, ct))
                return false;
            if (await memberRepo.AnyAsync(M => M.Phone == updatedMember.Phone && M.Id != id, ct))
                return false;

            //Update Member
            //UpdateMemberViewModel -> Member
            mapper.Map(updatedMember, member);

            return await memberRepo.UpdateAsync(ct) > 0;
        }

        public async Task<bool> DeleteMemberAsync(int id, CancellationToken ct = default)
        {
            var member = await memberRepo.GetFirstOrDefault(M => M.Id == id, ct:ct);
            if(member is null) return false;

            //Delete Member
            //Business Rule : You Cannot Delete Member Has Any Active Membership
            var flag = await membershipRepo.AnyAsync(M => M.MemberId == id && M.EndDate > DateTime.Now, ct);
            if (flag) return false;

            var result = await memberRepo.DeleteAsync(member, ct) > 0;
            if (result && member.Photo is not null)
            {
                attachmentService.Delete(member.Photo, "MembersPhoto");
            }
            return result;
        }

        public async Task<string?> GetMemberPhotoAsync(int memberId, CancellationToken ct = default)
        {
            return await memberRepo.GetPhotoAsync(memberId, ct);
        }
    }
}
