using Admin.Application.Mappers;
using Admin.Core.DTOs.employee_score_trans;
using Admin.Core.Global;
using Admin.Core.interfaces.Duty;
using Admin.Core.interfaces.employeescoretransaction;
using Admin.Core.models;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Admin.Application
{
    public class EmployeeScoreTransactionService
    {

        private readonly IEmployeeScoreTransaction<EmployeeScoreTransaction> _employeeScore;
        private readonly IConfiguration _configuration;


        public EmployeeScoreTransactionService(IEmployeeScoreTransaction<EmployeeScoreTransaction> employeeScore, IConfiguration configuration)
        {
            _employeeScore = employeeScore;
            _configuration = configuration;
        }


        public async Task<int> Bonuse(OperationEmployeeScoreTransactionDTO empScoreTransactionDto)
        {
            string type = $"Bonuse:{empScoreTransactionDto.reason}";
            int res = await _employeeScore.OperationCalculatorAsync(empScoreTransactionDto.taskId, empScoreTransactionDto.userId, empScoreTransactionDto.point,
               TransactionScoreType.ScoreTransactionType.Bonus, type);
           return res;
        }

        public async Task<int> Corrections(OperationEmployeeScoreTransactionDTO empScoreTransactionDto)
        {
            string type = $"Correction:{empScoreTransactionDto.reason}";
            int res =  await _employeeScore.OperationCalculatorAsync(empScoreTransactionDto.taskId, empScoreTransactionDto.userId, empScoreTransactionDto.point,
               TransactionScoreType.ScoreTransactionType.Bonus, type) ;
            return res;
        }


        public async Task<int> Penalites(OperationEmployeeScoreTransactionDTO empScoreTransactionDto)
        {


            string type = $"Penality:{empScoreTransactionDto.reason}";
            int res = await _employeeScore.OperationCalculatorAsync(empScoreTransactionDto.taskId, empScoreTransactionDto.userId, empScoreTransactionDto.point,
               TransactionScoreType.ScoreTransactionType.Penalty, type);
            return res;
        }


        public async Task<EmployeeScoreTransactionDTO> GetEmployeeScoreTransactionByIdAsync(int id)
        {
            var empScoreTrans = await _employeeScore.GetByIdAsync(id);
           return   EmployeeScoreTransactionMapper.ToDto(empScoreTrans);
        }

        public async Task<EmployeeScoreTransDetailDTO> GetEmployeeScoreTransactionDetailByIdAsync(int id)
        {
            return await _employeeScore.GetEmployeeScoreTransactionDetailAsync(id);
           
        }


    }
}
