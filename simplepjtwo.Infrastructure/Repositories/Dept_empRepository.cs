using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using simplepjtwo.Domain.Entities;
using simplepjtwo.Domain.Repositories;
using simplepjtwo.Infrastructure;

namespace simplepjtwo.Infrastructure.Repositories
{
    public class Dept_empRepository : IDept_empRepository
    {
        private readonly ApplicationDbContext _context;

        public Dept_empRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<DeptEmp> GetByIdAsync(string departmentName)
        {
            return await _context.DeptEmps.FindAsync(departmentName);
        }

        public async Task<IEnumerable<DeptEmp>> GetAllAsync()
        {
            return await _context.DeptEmps.ToListAsync();
        }

        public async Task AddAsync(DeptEmp deptEmp)
        {
            await _context.DeptEmps.AddAsync(deptEmp);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(DeptEmp deptEmp)
        {
            _context.DeptEmps.Update(deptEmp);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(string departmentName)
        {
            var entity = await GetByIdAsync(departmentName);
            if (entity != null)
            {
                _context.DeptEmps.Remove(entity);
                await _context.SaveChangesAsync();
            }
        }
    }
}