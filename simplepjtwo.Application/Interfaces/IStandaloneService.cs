using System.Threading.Tasks;
using simplepjtwo.Application.DTOs;

namespace simplepjtwo.Application.Interfaces
{
    public interface IStandaloneService
    {
        Task UpdateSalaryAsync(SalaryHistoryDto salaryHistoryDto);
    }
    Task ChangeManagerAsync(int employeeId, int managerId);

    Task UpdateSalaryAsync(int employeeId, decimal newSalary);

    Task UpdateSalary2Async(int employeeId, decimal newSalary);

    Task AddMarksAsync(int admissionNumber, int marks);

    Task ChangeDepartmentManagerAsync(int departmentId, int managerId);

    Task ChangeSalaryAsync(int employeeId, decimal newSalary);

    Task DeleteJobAsync(string jobId);

    Task<int> DeleteRowsAsync(string tableName, string condition);

    Task<string> GetHighestSalariedEmployeesAsync(int departmentId);

    Task<string> GetEmployeesByDeptAsync(int departmentId);

    Task<string> GetEmployeesByJobAsync(string jobId);

    Task<string> GetHighestPaidEmployeesAsync(int departmentId);

    Task<string> GetJobHistoryAsync(int employeeId);

    Task<string> GetTopEmployeesAsync(string jobId);

    Task<int?> ManagerJobHistoryAsync(int departmentId);
}