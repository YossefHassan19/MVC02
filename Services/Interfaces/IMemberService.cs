using MVC02.ViewModels.Member;

namespace MVC02.Services.Interfaces
{
    public interface IMemberService
    {
        Task<IEnumerable<MemberViewModel>> GetAllMemberAsync(CancellationToken ct = default);
        Task<MemberDetailsViewModel?> GetMemberDetailsAsync(int id, CancellationToken ct = default);
        Task<bool> AddAsync(CreateMemberViewModel createMember, CancellationToken ct = default);
        Task<UpdateMemberViewModel?> GetMemberToUpdateAsync(int id, CancellationToken ct = default);
        Task<bool> UpdateMemberAsync(int id,UpdateMemberViewModel updatedMember, CancellationToken ct = default);
        Task<bool> DeleteMemberAsync(int id, CancellationToken ct = default);
        Task<string?> GetMemberPhotoAsync(int memberId, CancellationToken ct = default);
    }
}
