using System.ComponentModel.DataAnnotations;

namespace HospitalManagement.API.DTOs
{
    public class UpdatePatientDto
    {
        [Required]
        [StringLength(100, MinimumLength = 2)]
        public string Name { get; set; }

        [Range(1, 120)]
        public int Age { get; set; }

        [Required]
        public string Gender { get; set; }

        [Required]
        [RegularExpression(@"^[6-9]\d{9}$",
            ErrorMessage = "Enter a valid 10-digit Indian mobile number.")]
        public string PhoneNumber { get; set; }
    }
}