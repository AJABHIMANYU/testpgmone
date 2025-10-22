using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using simplepjtwo.Domain.Entities;
using simplepjtwo.Domain.Repositories;
using simplepjtwo.Infrastructure;

namespace simplepjtwo.Infrastructure.Repositories
{
    public class Salary_historyRepository : ISalary_historyRepository
    {
        private readonly ApplicationDbContext _context;

        public Salary_historyRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<SalaryHistory> GetByIdAsync(int employeeId)
        {
            return await _context.SalaryHistories.FindAsync(employeeId);
        }

        public async Task<IEnumerable<SalaryHistory>> GetAllAsync()
        {
            return await _context.SalaryHistories.ToListAsync();
        }

        public async Task AddAsync(SalaryHistory salaryHistory)
        {
            await _context.SalaryHistories.AddAsync(salaryHistory);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(SalaryHistory salaryHistory)
        {
            _context.SalaryHistories.Update(salaryHistory);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int employeeId)
        {
            var entity = await GetByIdAsync(employeeId);
            if (entity != null)
            {
                _context.SalaryHistories.Remove(entity);
                await _context.SaveChangesAsync();
            }
        }
    }
}