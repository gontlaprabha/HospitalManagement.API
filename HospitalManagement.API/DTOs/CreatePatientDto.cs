using System.ComponentModel.DataAnnotations;

namespace HospitalManagement.API.DTOs
{
    public class CreatePatientDto
    {
        [Required]
        public string Name { get; set; }

        [Range(1,120)]
        public int Age { get; set; }

        [Required]
        public string Gender { get; set; }

        [Required]
        [StringLength(10, MinimumLength = 10)]
        [RegularExpression(@"^[6-9]\d{9}$",
     ErrorMessage = "Enter a valid 10-digit Indian mobile number.")]
        public string PhoneNumber { get; set; }


    }
}
