namespace DTO
{
    public class LessonScheduleDto
    {
        public int Id { get; set; }
        public int SubstitutionRequestId { get; set; }
        public DateOnly Date { get; set; }
        public TimeOnly StartTime { get; set; }
        public TimeOnly EndTime { get; set; }
        public string Grade { get; set; } = string.Empty;
        public int? ActualTeacherId { get; set; }
        public string? ActualTeacherName { get; set; }
        public int? SatisfactionRating { get; set; }
    }
}