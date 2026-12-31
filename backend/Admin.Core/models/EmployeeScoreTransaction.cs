using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Admin.Core.Global.TransactionScoreType;

namespace Admin.Core.models
{




    public class EmployeeScoreTransaction
    {
        public int Id { get; set; }

        [Required]
        [ForeignKey("User")]
        public int UserId { get; set; }

        [Required]
        [ForeignKey("TaskAssignment")]
        public int TaskAssignmentId { get; set; }

        public TaskAssignment TaskAssignment { get; set; }
        public int Points { get; set; }

        public ScoreTransactionType Type { get; set; }
        public string? Reason { get; set; }

        public DateTimeOffset CreatedAt { get; set; }
    }
}
