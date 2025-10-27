using AutoMapper;
using GymManagementBLL.Services.Interfaces;
using GymManagementBLL.ViewModels.SessionViewModels;
using GymManagementDA.Entities;
using GymManagementDA.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementBLL.Services.Classes
{
    public class SessionServices : ISessionService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public SessionServices(IUnitOfWork unitOfWork ,IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public bool CreateSession(CreateSessionViewModel createSessionViewModel)
        {

            try
            { //trainer exists?
                if (!IsTrainerExists(createSessionViewModel.TrainerId)) return false;

                //category exists?
                if (!IsCategoryExists(createSessionViewModel.CategoryId)) return false;

                //start date < end date
                if (!IsValidSessionDates(createSessionViewModel.StartDate, createSessionViewModel.EndDate)) return false;
                if (createSessionViewModel.Capacity > 25 || createSessionViewModel.Capacity < 0) return false;

                var session = _mapper.Map<Session>(createSessionViewModel);
                _unitOfWork.GetRepository<Session>().Add(session);
                return _unitOfWork.saveChanges() > 0;
            }
            catch(Exception ex)
            {
                Console.WriteLine($"Can't create Session: {ex}");

                return false;


            }
        }

        public SessionViewModel? GetSessionById(int sessionId)
        {
            var session = _unitOfWork.SessionReository.GetAllSessionsWithTrainersAndCategoryById(sessionId);
            if (session is null) return null;
            var MappedSession = _mapper.Map<Session, SessionViewModel>(session);
            MappedSession.AvailableSlots = MappedSession.Capacity - _unitOfWork.SessionReository.GetCountOfBookedSolt(MappedSession.Id);
            return MappedSession;

        }

        public IEnumerable<SessionViewModel> GettAllSessions()
        {
            var sessions = _unitOfWork.SessionReository.GetAllSessionsWithTrainersAndCategory();
            if (!sessions.Any()) return [];
       
            var MappedSessions = _mapper.Map<IEnumerable<Session>, IEnumerable<SessionViewModel>>(sessions);
            foreach (var session in MappedSessions)
            {
                session.AvailableSlots = session.Capacity - _unitOfWork.SessionReository.GetCountOfBookedSolt(session.Id);
            }
            return MappedSessions;



        }

        public UpdatedSessionViwMode? GetSessionForUpdate(int sessionId)
        {
            var session = _unitOfWork.GetRepository<Session>().GetById(sessionId);
            if (!IsSessionAvailableForUpdate(session!)) return null;
            var mappedSession = _mapper.Map<UpdatedSessionViwMode>(session);
            return mappedSession;   


        }


        public bool UpdateSession(int sessionId, UpdatedSessionViwMode updatedSessionViwMode)
        {
            try 
            {
                var session = _unitOfWork.GetRepository<Session>().GetById(sessionId);
                if (!IsSessionAvailableForUpdate(session!)) return false;
                //trainer exists?
                if (!IsTrainerExists(updatedSessionViwMode.TrainerId)) return false;
                //start date < end date
                if (!IsValidSessionDates(updatedSessionViwMode.StartDate, updatedSessionViwMode.EndDate)) return false;


                _mapper.Map(updatedSessionViwMode, session);
                session.UpdatedAt= DateTime.Now;
                _unitOfWork.GetRepository<Session>().Update(session!);
                return _unitOfWork.saveChanges() > 0;

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Can't update Session: {ex}");
                return false;
            }
        }

        public bool DeleteSession(int sessionId)
        {
            try
            {
                var repo = _unitOfWork.GetRepository<Session>();
                var session = repo.GetById(sessionId);
                if (!IsSessionAvailableForRemoving(session!)) return false;
                repo.Delete(session!);
                return _unitOfWork.saveChanges() > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Can't delete Session: {ex}");
                return false;
            }


        }

        public IEnumerable<TrainerSelectViewModel> GetTrainersForDropDown()
        {
            var data= _unitOfWork.GetRepository<Trainer>().GetAll()?? new List<Trainer>();
            return _mapper.Map<IEnumerable<TrainerSelectViewModel>>(data);
           
        }

        public IEnumerable<CategorySelectViewModel> GetCategoriesForDropDown()
        {
            var data = _unitOfWork.GetRepository<Category>().GetAll() ?? new List<Category>();
            
            return _mapper.Map<IEnumerable<CategorySelectViewModel>>(data);
            
        }


        #region Helper Methods
        private bool IsSessionAvailableForRemoving(Session session)
        {
            if (session is null) return false;
            //if upcoming 
            if (session.StartDate > DateTime.Now && session.EndDate>session.StartDate) return false; 

            // if ongoing
            if (session.StartDate > DateTime.Now) return false;

            //hav active bookings
            if (_unitOfWork.SessionReository.GetCountOfBookedSolt(session.Id) > 0) return false;
            return true;
        }
        private bool IsSessionAvailableForUpdate(Session session)
        {
            if(session is null) return false;
            //if completed 
            if (session.EndDate < DateTime.Now) return false;

            // if ongoing
            if (session.StartDate <= DateTime.Now && session.EndDate > DateTime.Now) return false;

            //hav active bookings
            if (_unitOfWork.SessionReository.GetCountOfBookedSolt(session.Id) > 0) return false;

            return true;

        }
        private bool IsValidSessionDates(DateTime startDate, DateTime endDate)
        {
            return startDate < endDate && startDate > DateTime.Now;
        }
        private bool IsTrainerExists(int trainerId)
        {
            var trainer = _unitOfWork.GetRepository<Trainer>().GetById(trainerId);
            return trainer is not null;
        }
        private bool IsCategoryExists(int categoryId)
        {
            var category = _unitOfWork.GetRepository<Category>().GetById(categoryId);
            return category is not null;
        }

       




        #endregion


    }
}
