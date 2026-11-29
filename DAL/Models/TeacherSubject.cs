using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Microsoft.EntityFrameworkCore;

namespace DAL.Models
{
    [PrimaryKey(nameof(TeacherId), nameof(SubjectId))]
    public class TeacherSubject
    {
        public int TeacherId { get; set; }
        public int SubjectId { get; set; }

        public Teacher? Teacher { get; set; }
        public Subject? Subject { get; set; }
    }
}
