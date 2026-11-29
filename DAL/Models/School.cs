using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


    namespace DAL.Models
    {
        public class School
        {
            public int Id { get; set; }
            public string Name { get; set; } = string.Empty;
            public int SchoolTypeId { get; set; }
            public int ManagerId { get; set; }
            public string City { get; set; } = string.Empty;
            public string Address { get; set; } = string.Empty;

            public SchoolType? SchoolType { get; set; }
            public Manager? Manager { get; set; }
            public List<SubstitutionRequest> SubstitutionRequests { get; set; } = new();
        }
    }

