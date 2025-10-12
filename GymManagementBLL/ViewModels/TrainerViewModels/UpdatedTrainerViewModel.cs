using GymManagementDA.Entities.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementBLL.ViewModels.TrainerViewModels
{
    internal class UpdatedTrainerViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Phone { get; set; } = null!;
        public int BuildingNumber { get; set; } 
        public string Street { get; set; } = null!;
        public string City { get; set; } = null!;
        public Specialties Specializations { get; set; }
    }
}
