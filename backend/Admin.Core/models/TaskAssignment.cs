using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Admin.Core.models
{
    public class TaskAssignment
    {
        public int Id { get; set; }

        [Required]
        [ForeignKey("User")]
        public int UserId { get; set; }

        public User User { get; set; }


        [Required]
        [ForeignKey("Task")]
        public int TaskId { get; set; }

        public Task Task { get; set; }
        public string Responsibility { get; set; }

        public DateTimeOffset? StartedAt { get; set; }
        public DateTimeOffset? SubmittedAt { get; set; }
        public DateTimeOffset? ApprovedAt { get; set; } = DateTimeOffset.MinValue;

        public byte Status { get; set; }

        public DateTimeOffset CompeletedAt { get; set; } = DateTimeOffset.MinValue;

        public List< EmployeeScoreTransaction> EmployeeScoreTransaction { get; set; } =  new List<EmployeeScoreTransaction>();

    }
}
