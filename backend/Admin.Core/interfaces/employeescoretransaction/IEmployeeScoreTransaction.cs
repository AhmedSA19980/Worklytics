using Admin.Core.DTOs.employee_score_trans;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Admin.Core.interfaces.employeescoretransaction
{
    public interface IEmployeeScoreTransaction <T> :  IReadRepository<T>  where T : class
    {


        Task<int> OperationCalculatorAsync(int taskId, int userId, int point,Enum scoreTransactionType, string season);
        Task<EmployeeScoreTransDetailDTO> GetEmployeeScoreTransactionDetailAsync(int empScoreTransId);



    }
}
