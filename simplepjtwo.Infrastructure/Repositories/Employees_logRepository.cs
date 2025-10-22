using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using simplepjtwo.Domain.Entities;
using simplepjtwo.Domain.Repositories;
using simplepjtwo.Infrastructure;

namespace simplepjtwo.Infrastructure.Repositories
{
    public class Employees_logRepository : IEmployees_logRepository
    {
        private readonly ApplicationDbContext _context;

        public Employees_logRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<EmployeesLog> GetByIdAsync(int employeeId)
        {
            return await _context.EmployeesLogs.FindAsync(employeeId);
        }

        public async Task<IEnumerable<EmployeesLog>> GetAllAsync()
        {
            return await _context.EmployeesLogs.ToListAsync();
        }

        public async Task AddAsync(EmployeesLog employeesLog)
        {
            await _context.EmployeesLogs.AddAsync(employeesLog);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(EmployeesLog employeesLog)
        {
            _context.EmployeesLogs.Update(employeesLog);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int employeeId)
        {
            var entity = await GetByIdAsync(employeeId);
            if (entity != null)
            {
                _context.EmployeesLogs.Remove(entity);
                await _context.SaveChangesAsync();
            }
        }
    }
}