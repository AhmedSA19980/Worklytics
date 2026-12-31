using Admin.Core.DTOs.employee_score_trans;
using Admin.Core.Global;
using Admin.Core.interfaces.employeescoretransaction;
using Admin.Core.models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Admin.Data
{
    public class EmployeeScoreTransactionRep : IEmployeeScoreTransaction<EmployeeScoreTransaction>
    {

        private readonly AppDbContext _context;

        public EmployeeScoreTransactionRep(AppDbContext context)
        {
            _context = context;
        }

        private async Task<int> ScoreOperation(int taskAssignmentId, int userId, int point ,TransactionScoreType.ScoreTransactionType type , string reason)
        {

            await using var transaction = await _context.Database.BeginTransactionAsync();

            int task_Id = _context.TaskAssignment.Find(taskAssignmentId).Id;
            int user_Id = _context.Users.Find(userId).Id;
            if(task_Id <= 0)throw new KeyNotFoundException("Task assignment is not found");
            if(user_Id <=0) throw new KeyNotFoundException("user is not found");

            var employeeScore = new EmployeeScoreTransaction
            {
                TaskAssignmentId = taskAssignmentId,
                UserId = userId,
                Points = point,
                Type = type,
                Reason = reason


            };
            var affectedRows = await _context.AddAsync(employeeScore);
            await _context.SaveChangesAsync();

            if (affectedRows == null) throw new Exception("Failed to create task assignment");



            var empPerformance = await _context.EmployeePerformances.
                     Where(p => p.UserId == userId)
                     .ExecuteUpdateAsync(setters => setters
                     .SetProperty(p => p.TotalPoints, p => p.TotalPoints + employeeScore.Points)
                     .SetProperty(p => p.LastUpdatedAt, DateTimeOffset.UtcNow)

                     );

            if (empPerformance == 0)

                throw new InvalidOperationException(
               "Employee failed to update  was not found.");


            await transaction.CommitAsync();

            return employeeScore.Id;


        }
      
        public async Task<EmployeeScoreTransaction> GetByIdAsync(int id)
        {
            return await _context.EmployeeScoreTransaction.FindAsync(id);
        }
        public async Task<int> OperationCalculatorAsync(int taskAssignmentId, int userId,  int point, Enum scoreType , string season)
        {
            scoreType = TransactionScoreType.ScoreTransactionType.Default;
            int result =await ScoreOperation(taskAssignmentId, userId, point, (TransactionScoreType.ScoreTransactionType)scoreType, season);
            return  result;
        }

        public  Task<EmployeeScoreTransDetailDTO> GetEmployeeScoreTransactionDetailAsync(int empScoreTransId)
        {
            return (Task<EmployeeScoreTransDetailDTO>)  _context.EmployeeScoreTransaction.Where(p => p.Id == empScoreTransId).Include(task => task.TaskAssignmentId)
                .Select(empscoretrans => new EmployeeScoreTransDetailDTO {
                     taskId = empscoretrans.TaskAssignmentId,
                     userId = empscoretrans.UserId,
                    point  = empscoretrans.Points,
                 
                     Responsibility = empscoretrans.TaskAssignment.Responsibility,
                     StartedAt  = (DateTimeOffset)empscoretrans.TaskAssignment.StartedAt,
                     SubmittedAt  = (DateTimeOffset)empscoretrans.TaskAssignment.SubmittedAt,
                     ApprovedAt = (DateTimeOffset)empscoretrans.TaskAssignment.ApprovedAt,
                     Status    =  empscoretrans.TaskAssignment.Status,
                     CompeletedAt  = empscoretrans .TaskAssignment.CompeletedAt,    
                     reason = empscoretrans.Reason
                });
        }
    }
}
