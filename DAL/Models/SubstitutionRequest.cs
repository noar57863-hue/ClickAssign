using System.ComponentModel.DataAnnotations.Schema;

namespace DAL.Models
{
    public class SubstitutionRequest
    {
        public int Id { get; set; }
        public int SchoolId { get; set; }
        public int SubjectId { get; set; }
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
        public int MinSeniorityYears { get; set; }
        public decimal OfferedHourlyRate { get; set; }
        public string RequirementsDescription { get; set; } = string.Empty;
        public RequestStatus Status { get; set; } = RequestStatus.Pending;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        [ForeignKey(nameof(SchoolId))]
        public School? School { get; set; }
        public Subject? Subject { get; set; }
        public List<LessonSchedule> LessonSchedules { get; set; } = new();
    }
}