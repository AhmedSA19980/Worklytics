using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Admin.Core.models
{
    public class EmployeeDepartment
    {
        public int Id { get; set; }

        [Required]
        public int UserId { get; set; }

        public User User { get; set; }

        [Required]
        public int DepartmentId { get; set; }

        public Department Department { get; set; }

        public bool IsPrimary { get; set; }

        public DateTimeOffset AssignedAt { get; set; }

        public DateTimeOffset? EndDate { get; set; }
    }
}
