using AutoMapper;
using GymManagementBLL.Services.Interfaces;
using GymManagementBLL.ViewModels.TrainerViewModels;
using GymManagementDA.Entities;
using GymManagementDA.Repositories.Classes;
using GymManagementDA.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementBLL.Services.Classes
{
    public class TrainerService : ITrainerService
    {
        private IUnitOfWork _UnitOfWork { get; }
        private IMapper Mapping { get; }

        public TrainerService(IUnitOfWork unitOfWork,IMapper mapping) {
            _UnitOfWork = unitOfWork;
            Mapping = mapping;
        }



        private bool EmailExists(string email)
        {
            return _UnitOfWork.GetRepository<Trainer>().GetAll(m => m.Email.ToLower() == email.ToLower()).Any();

        }
        private bool PhoneExists(string phone)
        {
            return _UnitOfWork.GetRepository<Trainer>().GetAll(m => m.Phone.ToLower() == phone.ToLower()).Any();

        }
        private bool hasActiveSession(int trainerId)
        {
            var activeMember = _UnitOfWork.GetRepository<Session>()
                                .GetAll(x=> x.TrainerId==trainerId && x.StartDate>DateTime.Now);
            return activeMember.Any();

        }



        public IEnumerable<TrainerViewModel> GetAllTrainers()
        {
            var trainers = _UnitOfWork.GetRepository<Trainer>().GetAll();
            if (trainers is null || !trainers.Any())
            {
                return [];
            }
            //var result = trainers.Select(x => new TrainerViewModel
            //{
            //    Id = x.Id,
            //    Name = x.Name,
            //    Email = x.Email,
            //    Phone = x.Phone,
            //    specialization = x.Specialty.ToString(),
            //});
            var result = Mapping.Map<IEnumerable<Trainer>, IEnumerable<TrainerViewModel>>(trainers);
            return result;
        }

        public bool createTrainer(CreateTrainerViewModel createTrainerViewModel)
        {
            var repo = _UnitOfWork.GetRepository<Trainer>();
            
            if (EmailExists(createTrainerViewModel.Email) || PhoneExists(createTrainerViewModel.Phone)) { return false; }
            //var trainer = new Trainer()
            //{
            //    Name = createTrainerViewModel.Name,
            //    Email = createTrainerViewModel.Email,
            //    Phone = createTrainerViewModel.Phone,
            //    BirthDay = createTrainerViewModel.DateOfBirth,
            //    Specialty = createTrainerViewModel.Specializations,
            //    Gender = createTrainerViewModel.Gender,
            //    Address = new Address()
            //    {
            //        BuildingNumber = createTrainerViewModel.BuildingNumber,
            //        Street = createTrainerViewModel.Street,
            //        City = createTrainerViewModel.City,


            //    }


            //};
            var trainer = Mapping.Map<Trainer>(createTrainerViewModel);

            repo.Add(trainer);
            return _UnitOfWork.saveChanges() > 0;

        }

        public TrainerViewModel? GetTrainerDetails(int trainerId)
        {

            var trainer = _UnitOfWork.GetRepository<Trainer>().GetById(trainerId);
            if (trainer == null) { return null; }

            var result = Mapping.Map<TrainerViewModel>(trainer);
            
            return result;
           
        }

        public UpdatedTrainerViewModel? GetTrainerToUpdate(int trainerId)
        {
            var trainer = _UnitOfWork.GetRepository<Trainer>().GetById(trainerId);
            if (trainer == null) { return null; }
            var result = Mapping.Map<UpdatedTrainerViewModel>(trainer);
            return result ;
            

        }

        public bool UpdateTrainer(int trainerId, UpdatedTrainerViewModel updatedTrainer)
        {
            var trainerToUpdate = _UnitOfWork.GetRepository<Trainer>().GetById(trainerId);
            var isEmail= _UnitOfWork.GetRepository<Trainer>().GetAll(t => t.Email.ToLower() == updatedTrainer.Email.ToLower() && t.Id != trainerId).Any();
            var isPhone= _UnitOfWork.GetRepository<Trainer>().GetAll(t => t.Phone.ToLower() == updatedTrainer.Phone.ToLower() && t.Id != trainerId).Any();
            if (trainerToUpdate is null || isEmail || isPhone) return false;
            var repo = _UnitOfWork.GetRepository<Trainer>();
            Mapping.Map(updatedTrainer, trainerToUpdate);
            trainerToUpdate.UpdatedAt = DateTime.Now;


            //trainerToUpdate.Email = updatedTrainer.Email;
            //trainerToUpdate.Phone = updatedTrainer.Phone;
            //trainerToUpdate.Address.BuildingNumber = updatedTrainer.BuildingNumber;
            //trainerToUpdate.Address.Street = updatedTrainer.Street;
            //trainerToUpdate.Address.City = updatedTrainer.City;
            //trainerToUpdate.Specialty = updatedTrainer.Specializations;
            //trainerToUpdate.UpdatedAt = DateTime.Now;

            repo.Update(trainerToUpdate);
            return _UnitOfWork.saveChanges() > 0;

        }

        public bool RemoveTrainer(int trainerId)
        {
            var repo = _UnitOfWork.GetRepository<Trainer>();
            var trainerToRemove = _UnitOfWork.GetRepository<Trainer>().GetById(trainerId);
            if (trainerToRemove is null|| hasActiveSession(trainerId) ) return false;
            repo.Delete(trainerToRemove);
            return _UnitOfWork.saveChanges() > 0;

        }
    }
}
