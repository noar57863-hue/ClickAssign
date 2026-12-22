namespace DTO
{
    public class TeacherDto
    {
        public int Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public int Age { get; set; }
        public int SeniorityYears { get; set; }
        public string City { get; set; } = string.Empty;
        public decimal MinHourlyRate { get; set; }
        public bool IsLookingForWork { get; set; }
        public bool WantsSmartAgent { get; set; }
        public string? Image { get; set; }
        public List<TeacherDayDto> TeacherDays { get; set; } = new();
    }
}
