using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Admin.Core.DTOs.employee_performance
{
    public class EmployeePerformanceDTO
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int TotalPoints { get; set; }

        public int CompletedTasksCount { get; set; }
        public DateTimeOffset LastUpdatedAt { get; set; }
    }
}
