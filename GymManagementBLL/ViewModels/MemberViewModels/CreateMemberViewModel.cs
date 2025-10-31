using GymManagementDA.Entities.Enums;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementBLL.ViewModels.MemberViewModels
{
    public class CreateMemberViewModel
    {

        [Required(ErrorMessage = "Profile photo is required")]
        [Display(Name = "Profile Photo")]
        public IFormFile PhotoFile { get; set; } = null!;


        [Required(ErrorMessage ="Name is required")]
        [StringLength(50,MinimumLength =2,ErrorMessage ="Name between 2 and 50 chars")]
        [RegularExpression (@"^[a-zA-Z\s]+$", ErrorMessage = "Name can only contain letters and spaces")]
        public string Name { get; set; } = null!;

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        [DataType (DataType.EmailAddress)]
        [StringLength (100,MinimumLength =5 ,ErrorMessage = "Email Between 5 and 100 chars")]
        public string Email { get; set; } = null!;
        [Required(ErrorMessage="Gender is required")]
        public Gender Gender { get; set; }
        [Required(ErrorMessage = "Phone is required")]
        [Phone(ErrorMessage = "Invalid phone number")]
        [RegularExpression(@"^(010|011|012|015)\d{8}$", ErrorMessage = "Phone number must be an Egyption Phone")]
        [DataType (DataType.PhoneNumber)]
        public string Phone { get; set; } = null!;
        [Required(ErrorMessage = "Date of Birth is required")]
        [DataType(DataType.Date)]
        public DateOnly DateOfBirth { get; set; }
        [Required(ErrorMessage = "BuildingNumber is required")]
        [Range(1,150,ErrorMessage = "BuildingNumber must be between 1 and 150")]
        public int BuildingNumber { get; set; }
        [Required(ErrorMessage = "Street is required")]
        [StringLength (30, MinimumLength = 2, ErrorMessage = "Street between 2 and 30 chars")]
        public string Street { get; set; } = null!;
        [Required(ErrorMessage = "City is required")]
        [StringLength(30, MinimumLength = 2, ErrorMessage = "City between 2 and 30 chars")]
        public string City { get; set; } = null!;


        [Required(ErrorMessage ="Health Record is Required")]
        public HealthRecordViewModel HealthRecordViewModel { get; set; } = null!;




    }
}
