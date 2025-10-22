using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using simplepjtwo.Application.Interfaces;

namespace simplepjtwo.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StandaloneController : ControllerBase
    {
        private readonly IStandaloneService _standaloneService;

        public StandaloneController(IStandaloneService standaloneService)
        {
            _standaloneService = standaloneService;
        }

        [HttpPost("change-manager")]
        public async Task<IActionResult> ChangeManagerAsync(int employeeId, int managerId)
        {
            await _standaloneService.ChangeManagerAsync(employeeId, managerId);
            return Ok();
        }

        [HttpPut("update-salary")]
        public async Task<IActionResult> UpdateSalaryAsync(int employeeId, decimal newSalary)
        {
            await _standaloneService.UpdateSalaryAsync(employeeId, newSalary);
            return Ok();
        }

        [HttpPut("update-salary2")]
        public async Task<IActionResult> UpdateSalary2Async(int employeeId, decimal newSalary)
        {
            await _standaloneService.UpdateSalary2Async(employeeId, newSalary);
            return Ok();
        }

        [HttpPost("add-marks")]
        public async Task<IActionResult> AddMarksAsync(int admissionNumber, int marks)
        {
            await _standaloneService.AddMarksAsync(admissionNumber, marks);
            return Ok();
        }

        [HttpPost("change-department-manager")]
        public async Task<IActionResult> ChangeDepartmentManagerAsync(int departmentId, int managerId)
        {
            await _standaloneService.ChangeDepartmentManagerAsync(departmentId, managerId);
            return Ok();
        }

        [HttpPut("change-salary")]
        public async Task<IActionResult> ChangeSalaryAsync(int employeeId, decimal newSalary)
        {
            await _standaloneService.ChangeSalaryAsync(employeeId, newSalary);
            return Ok();
        }

        [HttpDelete("delete-job")]
        public async Task<IActionResult> DeleteJobAsync(string jobId)
        {
            await _standaloneService.DeleteJobAsync(jobId);
            return Ok();
        }

        [HttpDelete("delete-rows")]
        public async Task<IActionResult> DeleteRowsAsync(string tableName, string condition)
        {
            int deletedRows = await _standaloneService.DeleteRowsAsync(tableName, condition);
            return Ok(deletedRows);
        }

        [HttpGet("highest-salaried-employees")]
        public async Task<IActionResult> GetHighestSalariedEmployeesAsync(int departmentId)
        {
            string result = await _standaloneService.GetHighestSalariedEmployeesAsync(departmentId);
            return Ok(result);
        }

        [HttpGet("employees-by-dept")]
        public async Task<IActionResult> GetEmployeesByDeptAsync(int departmentId)
        {
            string result = await _standaloneService.GetEmployeesByDeptAsync(departmentId);
            return Ok(result);
        }

        [HttpGet("employees-by-job")]
        public async Task<IActionResult> GetEmployeesByJobAsync(string jobId)
        {
            string result = await _standaloneService.GetEmployeesByJobAsync(jobId);
            return Ok(result);
        }

        [HttpGet("highest-paid-employees")]
        public async Task<IActionResult> GetHighestPaidEmployeesAsync(int departmentId)
        {
            string result = await _standaloneService.GetHighestPaidEmployeesAsync(departmentId);
            return Ok(result);
        }

        [HttpGet("job-history")]
        public async Task<IActionResult> GetJobHistoryAsync(int employeeId)
        {
            string result = await _standaloneService.GetJobHistoryAsync(employeeId);
            return Ok(result);
        }

        [HttpGet("top-employees")]
        public async Task<IActionResult> GetTopEmployeesAsync(string jobId)
        {
            string result = await _standaloneService.GetTopEmployeesAsync(jobId);
            return Ok(result);
        }

        [HttpGet("manager-job-history")]
        public async Task<IActionResult> ManagerJobHistoryAsync(int departmentId)
        {
            int? result = await _standaloneService.ManagerJobHistoryAsync(departmentId);
            return Ok(result);
        }
    }
}
