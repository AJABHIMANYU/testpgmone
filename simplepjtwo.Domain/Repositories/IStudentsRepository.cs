using System.Collections.Generic;
using System.Threading.Tasks;
using simplepjtwo.Domain.Entities;

namespace simplepjtwo.Domain.Repositories
{
    public interface IStudentsRepository
    {
        Task<Students> GetByIdAsync(int admno);
        Task<IEnumerable<Students>> GetAllAsync();
        Task AddAsync(Students student);
        Task UpdateAsync(Students student);
        Task DeleteAsync(int admno);
    }
}