using Admin.Core.DTOs.employee_score_trans;
using Admin.Core.DTOs.meeting;
using Admin.Core.models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Admin.Application.Mappers
{
    public static class EmployeeScoreTransactionMapper
    {

        public static EmployeeScoreTransaction ToEntity(this EmployeeScoreTransactionDTO employeeScoreTransDto)
        {

            return new EmployeeScoreTransaction
            {  
                Id = employeeScoreTransDto.Id,
                TaskAssignmentId = employeeScoreTransDto.TaskAssignmentId,
                UserId = employeeScoreTransDto.UserId,
                Points = employeeScoreTransDto.Points,
                Reason = employeeScoreTransDto.Reason,
                Type = employeeScoreTransDto.Type,
                CreatedAt = employeeScoreTransDto.CreatedAt,    

            };
        }

        public static EmployeeScoreTransactionDTO ToDto(this EmployeeScoreTransaction employeeScoreTrans)
        {

            return new EmployeeScoreTransactionDTO
            {  
                Id = employeeScoreTrans.Id,
                TaskAssignmentId = employeeScoreTrans.TaskAssignmentId,
                UserId = employeeScoreTrans.UserId,
                Points = employeeScoreTrans.Points,
                Reason = employeeScoreTrans.Reason,
                Type = employeeScoreTrans.Type,
                CreatedAt = employeeScoreTrans.CreatedAt,

            };
        }
    }
}
