using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models
{
    [PrimaryKey(nameof(TeacherId), nameof(SchoolTypeId))]
    public class TeacherSchoolType
    {
        public int TeacherId { get; set; }
        public int SchoolTypeId { get; set; }

        public Teacher? Teacher { get; set; }
        public SchoolType? SchoolType { get; set; }
    }
}
