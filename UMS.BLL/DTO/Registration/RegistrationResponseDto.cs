namespace UMS.BLL.DTO.Registration
{
    public class RegistrationResponseDto
    {
        public int id { get; set; }
        public int StudentId { get; set; }
        public int CourseId { get; set; }
        public DateTime RegistrationDate { get; set; }
        public string Semester { get; set; }
        public int Year { get; set; }
       
       
    }
}
