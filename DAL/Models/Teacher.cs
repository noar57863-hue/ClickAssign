using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Models
{
    //DAL
    public class Teacher : User
    {
        public string FullName { get; set; } = string.Empty;
        public int Age { get; set; }
        public int SeniorityYears { get; set; }
        public string City { get; set; } = string.Empty;
        public decimal MinHourlyRate { get; set; }
        public bool IsLookingForWork { get; set; } = true;
        public bool WantsSmartAgent { get; set; }
        public string? Image { get; set; }   // שם הקובץ בלבד
        public List<TeacherDay> TeacherDays { get; set; } = new();
    }
}
