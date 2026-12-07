namespace DTO
{
    public class TeacherSchoolTypeDto
    {
        public int TeacherId { get; set; }
        public string TeacherName { get; set; } = string.Empty;
        public int SchoolTypeId { get; set; }
        public string SchoolTypeName { get; set; } = string.Empty;
    }
}