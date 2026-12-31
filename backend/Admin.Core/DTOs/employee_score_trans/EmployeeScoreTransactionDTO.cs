using Admin.Core.models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Admin.Core.Global.TransactionScoreType;

namespace Admin.Core.DTOs.employee_score_trans
{
    public class EmployeeScoreTransactionDTO
    {

        public int Id { get; set; }

     
        public int UserId { get; set; }

   
        public int TaskAssignmentId { get; set; }
        public int Points { get; set; }

        public ScoreTransactionType Type { get; set; }
        public string Reason { get; set; }

        public DateTimeOffset CreatedAt { get; set; }
    }
}
