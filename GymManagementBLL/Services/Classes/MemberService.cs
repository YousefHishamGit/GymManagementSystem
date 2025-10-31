using AutoMapper;
using GymManagementBLL.Services.Attachment;
using GymManagementBLL.Services.Interfaces;
using GymManagementBLL.ViewModels.MemberViewModels;
using GymManagementDA.Entities;
using GymManagementDA.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementBLL.Services.Classes
{
    public class MemberService : IMemberService
    {
        
        
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IAttachementService attachementService;

        public MemberService(IUnitOfWork unitOfWork, IMapper mapper,IAttachementService attachementService) { 
                
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            this.attachementService = attachementService;
        }

        public IEnumerable<MemberViewModel> GetAllMembers()
        {
            var member = _unitOfWork.GetRepository<Member>().GetAll() ?? [];
            if (member is null || !member.Any())
            {
                return [];
            }
            //var result = member.Select(x => new MemberViewModel
            //{
            //    Id=x.Id,
            //    Name=x.Name,
            //    Photo=x.Photo,
            //    Email=x.Email,
            //    Phone=x.Phone,
            //    Geneder=x.Gender.ToString(),

            //});
            var result = _mapper.Map<IEnumerable<Member>, IEnumerable<MemberViewModel>>(member);
            return result;
            
        }
        public bool CreateMember(CreateMemberViewModel createMemberViewModel)
        {
            try
            {
                bool EmailExist =_unitOfWork.GetRepository<Member>().GetAll(m => m.Email.ToLower() == createMemberViewModel.Email.ToLower()).Any();
                bool phoneExist = _unitOfWork.GetRepository<Member>().GetAll(m => m.Phone.ToLower() == createMemberViewModel.Phone.ToLower()).Any();
                if (EmailExist || phoneExist)
                {
                    return false;
                }
                var photoPath = attachementService.Upload(createMemberViewModel.PhotoFile,"member");

                if (string.IsNullOrEmpty(photoPath))
                    return false;
                var member = _mapper.Map<Member>(createMemberViewModel);
                member.Photo = photoPath;
                _unitOfWork.GetRepository<Member>().Add(member);
                var isCreated= _unitOfWork.saveChanges() > 0;
                if (!isCreated)
                {
                    attachementService.delete(photoPath, "member");
                    return false;
                }
                else return isCreated;

            }
            catch (Exception)
            {
                return false;
            }

            
        }

        public MemberViewModel? GetMemberDetails(int id)
        {
            var member = _unitOfWork.GetRepository<Member>().GetById(id);
            if (member is null) return null;
            var result = new MemberViewModel
            {
               
                Name = member.Name,
                Email = member.Email,
                Phone = member.Phone,
                Geneder = member.Gender.ToString(),
                DateOfBirth = member.BirthDay.ToShortDateString(),
                Address = $"{member.Address?.BuildingNumber} - {member.Address?.Street} - {member.Address?.City}",
                Photo = member.Photo,
            };
            var membership = _unitOfWork.GetRepository<MemberShip>().GetAll(m => m.MemberId == id && m.Status== "Active").FirstOrDefault();
            if (membership is not null)
            {
                result.MembershipEndDate = membership.EndDate.ToShortDateString();
                result.MembershipStartDate = membership.CreatedAt?.ToShortDateString();
                var plan = _unitOfWork.GetRepository<Plan>().GetById(membership.PlanId);
                result.PlanName = plan?.Name;
            }
            return result;
        }

        public HealthRecordViewModel? GetMemberHealthRecord(int memberId)
        {
            var result = _unitOfWork.GetRepository<HealthRecord>().GetById(memberId);
            if (result is null) return null;
            return new HealthRecordViewModel
            {
                Weight = result.Weight,
                Height = result.Height,
                BloodType = result.BloodType,
                Notes = result.Note,
            }; 

        }

        public UpdatedMemberViewModel? GetMemberToUpdate(int memberId)
        {
            var member = _unitOfWork.GetRepository<Member>().GetById(memberId);
            if (member is null) return null;
            return new UpdatedMemberViewModel
            {
                Photo = member.Photo,
                Name = member.Name,
                Email = member.Email,
                Phone = member.Phone,
                BuildingNumber = member.Address?.BuildingNumber ?? 0,
                Street = member.Address?.Street ?? string.Empty,
                City = member.Address?.City ?? string.Empty,
            };

        }

        public bool UpdateMember(int memberId, UpdatedMemberViewModel updatedMember)
        {
            try
            {
                if (EmailExists(updatedMember.Email,memberId) || PhoneExists(updatedMember.Phone,memberId)) return false;

                var member = _unitOfWork.GetRepository<Member>().GetById(memberId);
                if (member is null) return false;

                member.Email = updatedMember.Email;
                member.Phone = updatedMember.Phone;
                member.Address!.BuildingNumber = updatedMember.BuildingNumber;
                member.Address!.Street = updatedMember.Street;
                member.Address!.City = updatedMember.City;
                member.UpdatedAt = DateTime.Now;

                 _unitOfWork.GetRepository<Member>().Update(member);
                return _unitOfWork.saveChanges() > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Update Member data :{ex}");
                return false;
            }





            }

        public bool RemoveMember(int memberId)
        {
            try {
                var member = _unitOfWork.GetRepository<Member>().GetById(memberId);
                if (member is null) return false;






                var SessionsId = _unitOfWork.GetRepository<MemberSession>().GetAll(x=>x.MemberId==memberId).Select(s=>s.SessionId);
                var isActive = _unitOfWork.GetRepository<Session>().GetAll(s=>SessionsId.Contains(s.Id)&& s.StartDate>DateTime.Now).Any();
                if (isActive) return false;






                
                var memberShip = _unitOfWork.GetRepository<MemberShip>().GetAll(x => x.MemberId == memberId);
                if(memberShip.Any())
                {
                    foreach (var item in memberShip)
                    {
                        _unitOfWork.GetRepository<MemberShip>().Delete(item);
                    }

                }
                _unitOfWork.GetRepository<Member>().Delete(member);
                var isDeleted= _unitOfWork.saveChanges() > 0;
                if (isDeleted)
                {
                    attachementService.delete(member.Photo!, "member");
                }
                return isDeleted;

            }
            catch
            (Exception ex)
            {
                Console.WriteLine($"Remove Member data :{ex}");
                return false;
            }

        }


        private bool EmailExists(string email , int id)
        {
            return _unitOfWork.GetRepository<Member>().GetAll(m => m.Id!=id && m.Email.ToLower() == email.ToLower() ).Any();

        }
        private bool PhoneExists(string phone,int id)
        {
            return _unitOfWork.GetRepository<Member>().GetAll(m =>m.Id!=id && m.Phone.ToLower() == phone.ToLower()).Any();

        }
    }
}
