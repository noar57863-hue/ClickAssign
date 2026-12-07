namespace DTO
{
    public class MatchDto
    {
        public int Id { get; set; }
        public int SubstitutionRequestId { get; set; }
        public int TeacherId { get; set; }
        public string TeacherName { get; set; } = string.Empty;
        public int Score { get; set; }
        public bool EmailSent { get; set; }
        public DateTime? EmailSentDate { get; set; }
        public string? TeacherResponse { get; set; }
    }
}