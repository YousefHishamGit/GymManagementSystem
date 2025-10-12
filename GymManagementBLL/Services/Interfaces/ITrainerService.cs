using GymManagementBLL.ViewModels.TrainerViewModels;
using GymManagementDA.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementBLL.Services.Interfaces
{
    internal interface ITrainerService
    {
        IEnumerable<TrainerViewModel> GetAllTrainers();
        bool  createTrainer(CreateTrainerViewModel createTrainerViewModel);
        TrainerViewModel? GetTrainerDetails(int traainerId);
        UpdatedTrainerViewModel? GetTrainerToUpdate(int trainerId);
        bool UpdateTrainer(int trainerId, UpdatedTrainerViewModel updatedTrainer);
        bool RemoveTrainer(int trainerId);

    }
}
