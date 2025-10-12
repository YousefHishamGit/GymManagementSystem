using GymManagementBLL.ViewModels.MemberViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementBLL.Services.Interfaces
{
    internal interface IMemberService
    {
        IEnumerable<MemberViewModel> GetAllMembers();
        bool CreateMember(CreateMemberViewModel createMemberViewModel);
        MemberViewModel? GetMemberDetails(int id);
        HealthRecordViewModel? GetMemberHealthRecord(int memberId);

        UpdatedMemberViewModel? GetMemberToUpdate(int memberId);
        bool UpdateMember(int memberId, UpdatedMemberViewModel updatedMember);
        bool RemoveMember(int memberId);

    }
}
