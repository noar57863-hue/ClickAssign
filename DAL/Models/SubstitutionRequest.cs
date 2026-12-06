using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
        public string Status { get; set; } = "Open";

        [ForeignKey(nameof(SchoolId))]
        public School? School { get; set; }
        public Subject? Subject { get; set; }
        public List<LessonSchedule> LessonSchedules { get; set; } = new();
    }
}