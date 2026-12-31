using Admin.Application;
using Admin.Core.DTOs.employee_performance;
using Admin.Core.DTOs.employee_score_trans;
using Microsoft.AspNetCore.Mvc;

namespace Admin.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeScoreTransactionController : ControllerBase
    {

        private readonly EmployeeScoreTransactionService _employeeScoreTransactionService;

        public EmployeeScoreTransactionController(EmployeeScoreTransactionService employeeScoreTransactionService)
        {
            _employeeScoreTransactionService = employeeScoreTransactionService;
        }


        [HttpGet("getEmployeeScoreTransactionByIdAsync", Name = "getEmployeeScoreTransactionByIdAsync")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<EmployeePerformanceDTO>> getEmployeeScoreTransactionByIdAsync(int empScoreTransactionId)
        {

            if (empScoreTransactionId < 0)
            {
                return BadRequest($"invalid input Id");
            }

            var empScoreTransaction = await _employeeScoreTransactionService.GetEmployeeScoreTransactionByIdAsync(empScoreTransactionId);

            if (empScoreTransactionId == null)
            {
                return NotFound($"Emp data is not found.");
            }
            return Ok(empScoreTransactionId);

        }

        [HttpGet("GetEmployeeScoreTransactionDetailByIdAsync", Name = "GetEmployeeScoreTransactionDetailByIdAsync")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<EmployeeScoreTransDetailDTO>> GetEmployeeScoreTransactionDetailByIdAsync(int empId)
        {

            if (empId < 0)
            {
                return BadRequest($"invalid input Id");
            }

            var empscoreTransaction = await _employeeScoreTransactionService.GetEmployeeScoreTransactionDetailByIdAsync(empId);

            if (empscoreTransaction == null)
            {
                return NotFound($"Emp trans score data is not found.");
            }
            return Ok(empscoreTransaction);

        }

        [HttpPost("Bonus", Name = "Bonus")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<int>> Bonus(OperationEmployeeScoreTransactionDTO operationEmployeeScoreTransactionDto)
        {
            if (operationEmployeeScoreTransactionDto == null  || operationEmployeeScoreTransactionDto.userId <= 0 ||
                operationEmployeeScoreTransactionDto.taskId <= 0 
                )
            {
                return BadRequest($"All field are required");
            }


            int Bonuse = await _employeeScoreTransactionService.Bonuse(operationEmployeeScoreTransactionDto);

            return CreatedAtRoute(
                     "AddBonuse",
                     new { Id = Bonuse  });

        }


        [HttpPost("Penalty", Name = "Penalty")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<int>> Penalty(OperationEmployeeScoreTransactionDTO operationEmployeeScoreTransactionDto)
        {
            if (operationEmployeeScoreTransactionDto == null || operationEmployeeScoreTransactionDto.userId <= 0 ||
                operationEmployeeScoreTransactionDto.taskId <= 0
                )
            {
                return BadRequest($"All field are required");
            }


            int Bonuse = await _employeeScoreTransactionService.Penalites(operationEmployeeScoreTransactionDto);

            return CreatedAtRoute(
                     "AddPenality",
                     new { Id = Bonuse });

        }


        [HttpPost("Correction", Name = "Correction")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<int>> Correction(OperationEmployeeScoreTransactionDTO operationEmployeeScoreTransactionDto)
        {
            if (operationEmployeeScoreTransactionDto == null || operationEmployeeScoreTransactionDto.userId <= 0 ||
                operationEmployeeScoreTransactionDto.taskId <= 0
                )
            {
                return BadRequest($"All field are required");
            }


            int Bonuse = await _employeeScoreTransactionService.Corrections(operationEmployeeScoreTransactionDto);

            return CreatedAtRoute(
                     "AddCorrection",
                     new { Id = Bonuse });

        }


    }
}
