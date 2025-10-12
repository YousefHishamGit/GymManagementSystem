using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementBLL.ViewModels.MemberViewModels
{
    internal class HealthRecordViewModel
    {
        [Required (ErrorMessage = "Height is required")]
        [Range(50,300,ErrorMessage ="Height must be between 50 and 300 cm")]
        public int Height { get; set; }
        [Required(ErrorMessage = "Weight is required")]
        [Range(20,500,ErrorMessage = "Weight must be between 20 and 500 kg")]
        public int Weight { get; set; }

        [Required(ErrorMessage = "Blood Type is required")]
        [RegularExpression(@"^(A|B|AB|O)[+-]$", ErrorMessage = "Blood Type must be A, B, AB, or O followed by + or -")]

        public string BloodType { get; set; } = null!;
        public string? Notes { get; set; }

    }
}
