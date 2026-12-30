using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Admin.Core.models
{
    public  class Department
    {

        [Key]
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        public string Description { get; set; }


        // Department manager (optional)  the relationship is configure explicitly .
        public int? ManagerId { get; set; }
        public User Manager { get; set; }


        // Employees belonging to this department
        public ICollection<User> Employees { get; set; }
            = new List<User>();


        public ICollection<EmployeeDepartment> EmployeeAssignments
        { get; set; } = new List<EmployeeDepartment>();

        [Required]
        public bool IsActive { get; set; }

        public ICollection<Position> Positions { get; set; }
        = new List<Position>();

    }
}
