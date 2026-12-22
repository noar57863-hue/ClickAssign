namespace DTO
{
    public class LessonSchedulePostDto
    {
        public int SubstitutionRequestId { get; set; }
        public DateOnly Date { get; set; }
        public TimeOnly StartTime { get; set; }
        public TimeOnly EndTime { get; set; }
        public string Grade { get; set; } = string.Empty;
    }
}