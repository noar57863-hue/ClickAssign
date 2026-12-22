namespace DTO
{
    public class SubstitutionRequestDto
    {
        public int Id { get; set; }
        public int SchoolId { get; set; }
        public string SchoolName { get; set; } = string.Empty;
        public int SubjectId { get; set; }
        public string SubjectName { get; set; } = string.Empty;
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
        public int MinSeniorityYears { get; set; }
        public decimal OfferedHourlyRate { get; set; }
        public string RequirementsDescription { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}