namespace UMS.BLL.DTO.Registration
{
    public class UpdateGradeDto
    {
        public int RegistrationId { get; set; }
        public string Grade { get; set; }
        public string Semester { get; set; }
        public int Year { get; set; }
        public DateTime UpdatedAt { get; set; }

    }
}
