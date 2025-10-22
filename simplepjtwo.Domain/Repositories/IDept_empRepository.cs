using System.Collections.Generic;
using System.Threading.Tasks;
using simplepjtwo.Domain.Entities;

namespace simplepjtwo.Domain.Repositories
{
    public interface IDept_empRepository
    {
        Task<Dept_emp> GetByIdAsync(string departmentName);
        Task<IEnumerable<Dept_emp>> GetAllAsync();
        Task AddAsync(Dept_emp deptEmp);
        Task UpdateAsync(Dept_emp deptEmp);
        Task DeleteAsync(string departmentName);
    }
}