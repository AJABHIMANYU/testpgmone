using System.Collections.Generic;
using System.Threading.Tasks;
using simplepjtwo.Domain.Entities;

namespace simplepjtwo.Domain.Repositories
{
    public interface ISalary_historyRepository
    {
        Task<Salary_history> GetByIdAsync(int employeeId);
        Task<IEnumerable<Salary_history>> GetAllAsync();
        Task AddAsync(Salary_history salaryHistory);
        Task UpdateAsync(Salary_history salaryHistory);
        Task DeleteAsync(int employeeId);
    }
}