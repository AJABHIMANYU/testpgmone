using System.Collections.Generic;
using System.Threading.Tasks;
using simplepjtwo.Domain.Entities;

namespace simplepjtwo.Domain.Repositories
{
    public interface IEmployees_logRepository
    {
        Task<Employees_log> GetByIdAsync(int employeeId);
        Task<IEnumerable<Employees_log>> GetAllAsync();
        Task AddAsync(Employees_log employeesLog);
        Task UpdateAsync(Employees_log employeesLog);
        Task DeleteAsync(int employeeId);
    }
}