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
    internal class TrainerService : ITrainerService
    {
        public IUnitOfWork _UnitOfWork { get; }
        public TrainerService(IUnitOfWork unitOfWork) {
            _UnitOfWork = unitOfWork;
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
            var result = trainers.Select(x => new TrainerViewModel
            {
                Id = x.Id,
                Name = x.Name,
                Email = x.Email,
                Phone = x.Phone,
                specialization = x.Specialty.ToString(),
            });
            return result;
        }

        public bool createTrainer(CreateTrainerViewModel createTrainerViewModel)
        {
            var repo = _UnitOfWork.GetRepository<Trainer>();
            if (EmailExists(createTrainerViewModel.Email) || PhoneExists(createTrainerViewModel.Phone)) { return false; }
            var trainer = new Trainer()
            {
                Name = createTrainerViewModel.Name,
                Email = createTrainerViewModel.Email,
                Phone = createTrainerViewModel.Phone,
                BirthDay = createTrainerViewModel.DateOfBirth,
                Specialty = createTrainerViewModel.Specializations,
                Gender = createTrainerViewModel.Gender,
                Address = new Address()
                {
                    BuildingNumber = createTrainerViewModel.BuildingNumber,
                    Street = createTrainerViewModel.Street,
                    City = createTrainerViewModel.City,


                }


            };
            repo.Add(trainer);
            return _UnitOfWork.saveChanges() > 0;

        }

        public TrainerViewModel? GetTrainerDetails(int trainerId)
        {

            var trainer = _UnitOfWork.GetRepository<Trainer>().GetById(trainerId);
            if (trainer == null) { return null; }
            return new TrainerViewModel
            {
                Name = trainer.Name,
                Email = trainer.Email,
                Phone = trainer.Phone,
                specialization = trainer.Specialty.ToString(),
                DateOfBirth = trainer.BirthDay.ToString("dd/MM/yyyy"),
                Address = $"{trainer.Address.BuildingNumber} - {trainer.Address.Street} - {trainer.Address.City}"





            };
        }

        public UpdatedTrainerViewModel? GetTrainerToUpdate(int trainerId)
        {
            var trainer = _UnitOfWork.GetRepository<Trainer>().GetById(trainerId);
            if (trainer == null) { return null; }
            return new UpdatedTrainerViewModel
            {
                Id = trainer.Id,
                Name = trainer.Name,
                Email = trainer.Email,
                Phone = trainer.Phone,
                Specializations = trainer.Specialty,
                BuildingNumber = trainer.Address.BuildingNumber,
                Street = trainer.Address.Street,
                City = trainer.Address.City,
            };

        }

        public bool UpdateTrainer(int trainerId, UpdatedTrainerViewModel updatedTrainer)
        {
            var trainerToUpdate = _UnitOfWork.GetRepository<Trainer>().GetById(trainerId);
            if (trainerToUpdate is null || EmailExists(updatedTrainer.Email) || PhoneExists(updatedTrainer.Phone)) return false;
            var repo = _UnitOfWork.GetRepository<Trainer>();

            trainerToUpdate.Email = updatedTrainer.Email;
            trainerToUpdate.Phone = updatedTrainer.Phone;
            trainerToUpdate.Address.BuildingNumber = updatedTrainer.BuildingNumber;
            trainerToUpdate.Address.Street = updatedTrainer.Street;
            trainerToUpdate.Address.City = updatedTrainer.City;
            trainerToUpdate.Specialty = updatedTrainer.Specializations;
            trainerToUpdate.UpdatedAt = DateTime.Now;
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
