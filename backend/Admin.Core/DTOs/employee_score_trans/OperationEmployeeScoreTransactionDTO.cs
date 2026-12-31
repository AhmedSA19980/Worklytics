using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Admin.Core.DTOs.employee_score_trans
{
    public class OperationEmployeeScoreTransactionDTO
    {
       public int taskId {  get; set; }
       public int userId { get; set; }
      public int point { get; set; }
 
      public  string reason { get; set; }
    }
}
