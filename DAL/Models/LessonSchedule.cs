using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Models
{

        public class LessonSchedule
        {
            public int Id { get; set; }
            public int SubstitutionRequestId { get; set; }
            public DateOnly Date { get; set; }
            public TimeOnly StartTime { get; set; }
            public TimeOnly EndTime { get; set; }
            public string Grade { get; set; } = string.Empty;

            public int? ActualTeacherId { get; set; }
            public int? SatisfactionRating { get; set; }

            public SubstitutionRequest? SubstitutionRequest { get; set; }
            public Teacher? ActualTeacher { get; set; }
        }
    
}
