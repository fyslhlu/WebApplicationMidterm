using System.ComponentModel.DataAnnotations;

namespace UMS.BLL.DTO.Registration
{
    public class CreateRegistrationDto
    {
        [Required]
        public int StudentId { get; set; }

        [Required]
        public int CourseId { get; set; }

        [Required]
        public DateTime RegistrationDate { get; set; }

        [Required]
        public string Semester { get; set; }

        [Required]

        public int Year { get; set; }



    }
}
