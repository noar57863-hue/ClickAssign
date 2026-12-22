namespace DTO
{
    public class SubstitutionRequestPostDto
    {
        public int SchoolId { get; set; }
        public int SubjectId { get; set; }
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
        public int MinSeniorityYears { get; set; }
        public decimal OfferedHourlyRate { get; set; }
        public string? RequirementsDescription { get; set; }
    }
}