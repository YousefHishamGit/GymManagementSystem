using AutoMapper;
using GymManagementBLL.ViewModels.MemberViewModels;
using GymManagementBLL.ViewModels.SessionViewModels;
using GymManagementDA.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementBLL
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Session, SessionViewModel>()
                .ForMember(dest => dest.CategoryName,

                option => option.MapFrom(src => src.Category.CategoryName))



                .ForMember(dest => dest.TrainerName,
                    option => option.MapFrom(src => src.Trainer.Name))
                .ForMember(dest => dest.AvailableSlots,
                    option => option.Ignore());


            CreateMap<CreateSessionViewModel, Session>();
            CreateMap<Session, UpdatedSessionViwMode>();


            CreateMap<Member, MemberViewModel>().
                ForMember(memberOptions => memberOptions.Geneder,
                opt =>opt.MapFrom(src => src.Gender.ToString()));


            CreateMap<CreateMemberViewModel, Member>();







        }
    }
}
