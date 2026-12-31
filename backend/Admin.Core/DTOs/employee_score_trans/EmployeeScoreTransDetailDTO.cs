using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Admin.Core.DTOs.employee_score_trans
{
    public class EmployeeScoreTransDetailDTO
    {
        public int EmployeeScoreTransaction { get; set; }
        public int taskId { get; set; }
        public int userId { get; set; }
        public int point { get; set; }
        
        public string Responsibility { get; set; }

        public DateTimeOffset StartedAt { get; set; }
        public DateTimeOffset SubmittedAt { get; set; }
        public DateTimeOffset ApprovedAt { get; set; }

        public byte Status { get; set; }

        public DateTimeOffset CompeletedAt { get; set; } 
        public string reason { get; set; }
    }
}
