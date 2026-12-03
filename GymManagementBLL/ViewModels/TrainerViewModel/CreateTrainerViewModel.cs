using GymManagementDAL.Entities.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace GymManagementBLL.ViewModels.TrainerViewModel
{
    internal class CreateTrainerViewModel
    {

        [Required(ErrorMessage = "Name is required.")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Name must be between 2 and 50 letters")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "Name can contain only letters and spaces")]

        public string Name { get; set; } = null!;

        [Required(ErrorMessage = "Email is required.")]
        [StringLength(100, MinimumLength = 7, ErrorMessage = "Email must be between 7 and 100 letters")]
        [EmailAddress(ErrorMessage = "Invalid Email Address")]
        [DataType(DataType.EmailAddress)]

        public string Email { get; set; } = null!;

        [Required(ErrorMessage = "Phone is required.")]
        [StringLength(20, MinimumLength = 10, ErrorMessage = "Phone must be between 10 and 20 characters")]
        [DataType(DataType.PhoneNumber)]

        public string Phone { get; set; } = null!;

        [Required(ErrorMessage = "Date of Birth is required.")]
        [DataType(DataType.Date)]

        public DateOnly? DateOfBirth { get; set; }

        [Required(ErrorMessage = "Gender is required.")]
        public Gender Gender { get; set; } 

        [Required(ErrorMessage = "Building Number is required.")]
        [Range(1, 9000, ErrorMessage = "Building Number must be between 1 and 9000")]
        public int BuildingNumber { get; set; }

        [Required(ErrorMessage = "Street is required.")]
        [StringLength(30, MinimumLength = 2, ErrorMessage = "Street must be between 2 and 30 letters")]
        public string Street { get; set; } = null!;

        [Required(ErrorMessage = "City is required.")]
        [StringLength(30, MinimumLength = 2, ErrorMessage = "City must be between 2 and 30 letters")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "City can contain only letters and spaces")]
        public string City { get; set; } = null!;

        [Required(ErrorMessage = "Specialities is required.")]
        public Specialities Specialities { get; set; }    
    }
}
