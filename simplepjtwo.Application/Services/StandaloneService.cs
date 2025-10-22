using System;
using System.Threading.Tasks;
using simplepjtwo.Application.DTOs;
using simplepjtwo.Application.Interfaces;
using simplepjtwo.Domain.Repositories;

namespace simplepjtwo.Application.Services
{
    public class StandaloneService : IStandaloneService
    {
        private readonly ISalary_historyRepository _salaryHistoryRepository;

        public StandaloneService(ISalary_historyRepository salaryHistoryRepository)
        {
            _salaryHistoryRepository = salaryHistoryRepository;
        }

        public async Task UpdateSalaryAsync(SalaryHistoryDto salaryHistoryDto)
        {
            // Retrieve the current salary history for the employee
            var currentSalaryHistory = await _salaryHistoryRepository.GetByIdAsync(salaryHistoryDto.EmployeeId);

            // Business Rule: Salary cannot be decreased
            if (salaryHistoryDto.NewSalary < currentSalaryHistory.NewSalary)
            {
                throw new ArgumentException("Salary cannot be decreased");
            }

            // Business Rule: Salary cannot be changed within 3 months of previous change
            if ((DateTime.Now - currentSalaryHistory.Changed).TotalDays < 90)
            {
                throw new ArgumentException("Salary cannot be changed within 3 months of previous change");
            }

            // Update the salary history
            currentSalaryHistory.OldSalary = currentSalaryHistory.NewSalary;
            currentSalaryHistory.NewSalary = salaryHistoryDto.NewSalary;
            currentSalaryHistory.Changed = DateTime.Now;

            await _salaryHistoryRepository.UpdateAsync(currentSalaryHistory);
        }

        public async Task ChangeManagerAsync(int employeeId, int managerId)
        {
            var employee = await _employeesRepository.GetByIdAsync(employeeId);
            if (employee == null)
            {
                throw new ApplicationException("Employee not found");
            }

            var manager = await _employeesRepository.GetByIdAsync(managerId);
            if (manager == null)
            {
                throw new ApplicationException("Manager not found");
            }

            if (employee.DepartmentId != manager.DepartmentId)
            {
                throw new ApplicationException("Employee and Manager do not belong to the same department");
            }

            employee.ManagerId = managerId;
            await _employeesRepository.UpdateAsync(employee);
        }

        public async Task UpdateSalaryAsync(int employeeId, decimal newSalary)
        {
            var employee = await _employeesRepository.GetByIdAsync(employeeId);
            if (employee == null)
            {
                throw new ApplicationException($"Employee Id [{employeeId}] Not Found");
            }

            if (newSalary < employee.Salary)
            {
                throw new ApplicationException("Salary cannot be decreased");
            }

            var lastSalaryChange = await _salaryHistoryRepository.GetLastSalaryChangeAsync(employeeId);
            if (lastSalaryChange != null && (DateTime.Now - lastSalaryChange.Changed).TotalDays < 90)
            {
                throw new ApplicationException("Salary cannot be changed within 3 months of previous change");
            }

            employee.Salary = newSalary;
            await _employeesRepository.UpdateAsync(employee);
        }

        public async Task UpdateSalary2Async(int employeeId, decimal newSalary)
        {
            var employee = await _employeesRepository.GetByIdAsync(employeeId);
            if (employee == null)
            {
                throw new ApplicationException($"Employee Id [{employeeId}] Not Found");
            }

            if (newSalary <= employee.Salary)
            {
                throw new ApplicationException("New salary cannot be same or less than existing salary");
            }

            var lastSalaryChange = await _salaryHistoryRepository.GetLastSalaryChangeAsync(employeeId);
            if (lastSalaryChange != null && (DateTime.Now - lastSalaryChange.Changed).TotalDays < 90)
            {
                throw new ApplicationException("Salary cannot be changed within 3 months of previous change");
            }

            var salaryHistory = new SalaryHistory
            {
                EmployeeId = employeeId,
                OldSalary = employee.Salary,
                NewSalary = newSalary,
                Changed = DateTime.Now
            };
            await _salaryHistoryRepository.AddAsync(salaryHistory);

            employee.Salary = newSalary;
            await _employeesRepository.UpdateAsync(employee);
        }

        public async Task AddMarksAsync(int admissionNumber, int marks)
        {
            var student = await _studentsRepository.GetByIdAsync(admissionNumber);
            if (student == null)
            {
                throw new ApplicationException("Student not found");
            }

            var marksList = student.Marks.Split(',').Select(int.Parse).ToList();
            marksList.Add(marks);
            student.Marks = string.Join(",", marksList);

            await _studentsRepository.UpdateAsync(student);
        }

        public async Task ChangeDepartmentManagerAsync(int departmentId, int managerId)
        {
            var department = await _departmentsRepository.GetByIdAsync(departmentId);
            if (department == null)
            {
                throw new ApplicationException("Department not found");
            }

            var manager = await _employeesRepository.GetByIdAsync(managerId);
            if (manager == null)
            {
                throw new ApplicationException("Employee is not found!");
            }

            if (manager.DepartmentId != departmentId)
            {
                throw new ApplicationException("Employee cannot head department that he/she does not belong to");
            }

            department.ManagerId = managerId;
            await _departmentsRepository.UpdateAsync(department);
        }

        public async Task ChangeSalaryAsync(int employeeId, decimal newSalary)
        {
            var employee = await _employeeRepository.GetByIdAsync(employeeId);
            if (employee == null)
            {
                throw new ApplicationException("Employee Not Found");
            }

            if (newSalary < employee.Salary)
            {
                throw new ApplicationException("Salary cannot be decreased");
            }

            var lastSalaryChange = await _salaryHistoryRepository.GetLastSalaryChangeAsync(employeeId);
            if (lastSalaryChange != null && (DateTime.Now - lastSalaryChange.Changed).TotalDays < 90)
            {
                throw new ApplicationException("Salary cannot be changed within 3 months of previous change");
            }

            employee.Salary = newSalary;
            await _employeeRepository.UpdateAsync(employee);

            var salaryHistory = new SalaryHistory
            {
                EmployeeId = employeeId,
                OldSalary = employee.Salary,
                NewSalary = newSalary,
                Changed = DateTime.Now
            };
            await _salaryHistoryRepository.AddAsync(salaryHistory);
        }

        public async Task DeleteJobAsync(string jobId)
        {
            var employeeCount = await _employeeRepository.CountByJobIdAsync(jobId);
            var jobHistoryCount = await _jobHistoryRepository.CountByJobIdAsync(jobId);

            if (employeeCount + jobHistoryCount > 0)
            {
                throw new ApplicationException("Job cannot be deleted as it has employees");
            }

            var job = await _jobRepository.GetByIdAsync(jobId);
            if (job == null)
            {
                throw new ApplicationException("Invalid Job Id");
            }

            await _jobRepository.DeleteAsync(jobId);
        }

        public async Task<int> DeleteRowsAsync(string tableName, string condition)
        {
            try
            {
                var rowsDeleted = await _genericRepository.DeleteRowsAsync(tableName, condition);
                return rowsDeleted;
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Error: " + ex.Message);
            }
        }

        public async Task<string> GetHighestSalariedEmployeesAsync(int departmentId)
        {
            var employees = await _employeeRepository.GetHighestSalariedEmployeesByDeptAsync(departmentId);
            return string.Join(",", employees.Select(e => e.FirstName));
        }

        public async Task<string> GetEmployeesByDeptAsync(int departmentId)
        {
            var employees = await _employeeRepository.GetEmployeesByDeptAsync(departmentId);
            return string.Join(",", employees.Select(e => e.FirstName));
        }

        public async Task<string> GetEmployeesByJobAsync(string jobId)
        {
            var employees = await _context.Employees
                .Where(e => e.JobId == jobId)
                .OrderBy(e => e.FirstName)
                .Select(e => e.FirstName)
                .ToListAsync();

            return string.Join(",", employees);
        }

        public async Task<string> GetHighestPaidEmployeesAsync(int departmentId)
        {
            var maxSalary = await _context.Employees
                .Where(e => e.DepartmentId == departmentId)
                .MaxAsync(e => e.Salary);

            var employees = await _context.Employees
                .Where(e => e.DepartmentId == departmentId && e.Salary == maxSalary)
                .Select(e => e.FirstName)
                .ToListAsync();

            return string.Join(",", employees);
        }

        public async Task<string> GetJobHistoryAsync(int employeeId)
        {
            var jobTitles = await _context.Jobs
                .Where(j => _context.JobHistory
                    .Where(jh => jh.EmployeeId == employeeId)
                    .Select(jh => jh.JobId)
                    .Contains(j.JobId))
                .Select(j => j.JobTitle)
                .ToListAsync();

            return string.Join(",", jobTitles);
        }

        public async Task<string> GetTopEmployeesAsync(string jobId)
        {
            var maxSalary = await _context.Employees
                .Where(e => e.JobId == jobId)
                .MaxAsync(e => e.Salary);

            var employees = await _context.Employees
                .Where(e => e.JobId == jobId && e.Salary == maxSalary)
                .Select(e => e.FirstName)
                .ToListAsync();

            return string.Join(",", employees);
        }

        public async Task<int?> ManagerJobHistoryAsync(int departmentId)
        {
            var managerId = await _context.Departments
                .Where(d => d.DepartmentId == departmentId)
                .Select(d => d.ManagerId)
                .FirstOrDefaultAsync();

            if (managerId == null)
            {
                return null;
            }

            var jobCount = await _context.JobHistory
                .Where(jh => jh.EmployeeId == managerId)
                .CountAsync();

            return jobCount;
        }
    }
}