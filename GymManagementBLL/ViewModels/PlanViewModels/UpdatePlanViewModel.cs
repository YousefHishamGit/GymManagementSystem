using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementBLL.ViewModels.PlanViewModels
{
    internal class UpdatePlanViewModel
    {
        [Required(ErrorMessage = "Plan Name is required")]
        [StringLength(50, ErrorMessage = "Plan Name cannot be longer than 50 characters")]
        public String PlanName { get; set; } = null!;

        [Required(ErrorMessage = "Description is required")]
        [StringLength(200,MinimumLength =5, ErrorMessage = "Description must be Between 5 and 200 characters")]
        public String Description { get; set; } = null!;

        [Required(ErrorMessage = "DurationDays is required")]
        [Range(1, 365, ErrorMessage = "Duration must be between 1 and 365 days")]
        public int DurationDays { get; set; }

        [Required(ErrorMessage = "Price is required")]
        [Range(0.1, 10000.00, ErrorMessage = "Price must be between 0.1 and 10000")]
        public decimal Price { get; set; }

    }
}
