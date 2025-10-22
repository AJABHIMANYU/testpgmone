using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using simplepjtwo.Domain.Entities;
using simplepjtwo.Infrastructure;
using simplepjtwo.Infrastructure.Repositories;
using Xunit;

namespace simplepjtwo.Infrastructure.Tests.Repositories
{
    /// <summary>
    /// Unit tests for the Salary_historyRepository class using an in-memory SQLite database.
    /// </summary>
    public class Salary_historyRepositoryTests
    {
        [Fact]
        public async Task GetByIdAsync_ExistingId_ReturnsCorrectEntity()
        {
            using var connection = new SqliteConnection("DataSource=:memory:");
            await connection.OpenAsync();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using (var context = new ApplicationDbContext(options))
            {
                await context.Database.EnsureCreatedAsync();

                var salaryHistory = new SalaryHistory
                {
                    EmployeeId = 1,
                    OldSalary = 50000m,
                    NewSalary = 55000m,
                    Changed = DateTime.UtcNow
                };

                await context.SalaryHistories.AddAsync(salaryHistory);
                await context.SaveChangesAsync();
            }

            using (var context = new ApplicationDbContext(options))
            {
                var repository = new Salary_historyRepository(context);
                var result = await repository.GetByIdAsync(1);

                Assert.NotNull(result);
                Assert.Equal(1, result.EmployeeId);
                Assert.Equal(50000m, result.OldSalary);
                Assert.Equal(55000m, result.NewSalary);
            }
        }

        [Fact]
        public async Task GetByIdAsync_NonExistentId_ReturnsNull()
        {
            using var connection = new SqliteConnection("DataSource=:memory:");
            await connection.OpenAsync();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using (var context = new ApplicationDbContext(options))
            {
                await context.Database.EnsureCreatedAsync();
            }

            using (var context = new ApplicationDbContext(options))
            {
                var repository = new Salary_historyRepository(context);
                var result = await repository.GetByIdAsync(999);

                Assert.Null(result);
            }
        }

        [Fact]
        public async Task GetAllAsync_MultipleEntities_ReturnsAllEntities()
        {
            using var connection = new SqliteConnection("DataSource=:memory:");
            await connection.OpenAsync();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using (var context = new ApplicationDbContext(options))
            {
                await context.Database.EnsureCreatedAsync();

                var salaryHistories = new List<SalaryHistory>
                {
                    new SalaryHistory { EmployeeId = 1, OldSalary = 50000m, NewSalary = 55000m, Changed = DateTime.UtcNow },
                    new SalaryHistory { EmployeeId = 2, OldSalary = 60000m, NewSalary = 65000m, Changed = DateTime.UtcNow }
                };

                await context.SalaryHistories.AddRangeAsync(salaryHistories);
                await context.SaveChangesAsync();
            }

            using (var context = new ApplicationDbContext(options))
            {
                var repository = new Salary_historyRepository(context);
                var result = await repository.GetAllAsync();

                Assert.Equal(2, result.Count());
            }
        }

        [Fact]
        public async Task GetAllAsync_EmptyDatabase_ReturnsEmptyCollection()
        {
            using var connection = new SqliteConnection("DataSource=:memory:");
            await connection.OpenAsync();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using (var context = new ApplicationDbContext(options))
            {
                await context.Database.EnsureCreatedAsync();
            }

            using (var context = new ApplicationDbContext(options))
            {
                var repository = new Salary_historyRepository(context);
                var result = await repository.GetAllAsync();

                Assert.Empty(result);
            }
        }

        [Fact]
        public async Task AddAsync_ValidEntity_PersistsSuccessfully()
        {
            using var connection = new SqliteConnection("DataSource=:memory:");
            await connection.OpenAsync();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using (var context = new ApplicationDbContext(options))
            {
                await context.Database.EnsureCreatedAsync();

                var salaryHistory = new SalaryHistory
                {
                    EmployeeId = 1,
                    OldSalary = 50000m,
                    NewSalary = 55000m,
                    Changed = DateTime.UtcNow
                };

                var repository = new Salary_historyRepository(context);
                await repository.AddAsync(salaryHistory);
            }

            using (var context = new ApplicationDbContext(options))
            {
                var result = await context.SalaryHistories.FindAsync(1);

                Assert.NotNull(result);
                Assert.Equal(1, result.EmployeeId);
                Assert.Equal(50000m, result.OldSalary);
                Assert.Equal(55000m, result.NewSalary);
            }
        }

        [Fact]
        public async Task UpdateAsync_ExistingEntity_ChangesPersist()
        {
            using var connection = new SqliteConnection("DataSource=:memory:");
            await connection.OpenAsync();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using (var context = new ApplicationDbContext(options))
            {
                await context.Database.EnsureCreatedAsync();

                var salaryHistory = new SalaryHistory
                {
                    EmployeeId = 1,
                    OldSalary = 50000m,
                    NewSalary = 55000m,
                    Changed = DateTime.UtcNow
                };

                await context.SalaryHistories.AddAsync(salaryHistory);
                await context.SaveChangesAsync();
            }

            using (var context = new ApplicationDbContext(options))
            {
                var repository = new Salary_historyRepository(context);
                var salaryHistory = await repository.GetByIdAsync(1);
                salaryHistory.NewSalary = 60000m;

                await repository.UpdateAsync(salaryHistory);
            }

            using (var context = new ApplicationDbContext(options))
            {
                var result = await context.SalaryHistories.FindAsync(1);

                Assert.NotNull(result);
                Assert.Equal(60000m, result.NewSalary);
            }
        }

        [Fact]
        public async Task UpdateAsync_NonExistentEntity_NoChangesPersist()
        {
            using var connection = new SqliteConnection("DataSource=:memory:");
            await connection.OpenAsync();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using (var context = new ApplicationDbContext(options))
            {
                await context.Database.EnsureCreatedAsync();
            }

            using (var context = new ApplicationDbContext(options))
            {
                var repository = new Salary_historyRepository(context);
                var salaryHistory = new SalaryHistory
                {
                    EmployeeId = 999,
                    OldSalary = 50000m,
                    NewSalary = 55000m,
                    Changed = DateTime.UtcNow
                };

                await repository.UpdateAsync(salaryHistory);
            }

            using (var context = new ApplicationDbContext(options))
            {
                var result = await context.SalaryHistories.FindAsync(999);

                Assert.Null(result);
            }
        }

        [Fact]
        public async Task DeleteAsync_ExistingEntity_RemovedFromDatabase()
        {
            using var connection = new SqliteConnection("DataSource=:memory:");
            await connection.OpenAsync();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using (var context = new ApplicationDbContext(options))
            {
                await context.Database.EnsureCreatedAsync();

                var salaryHistory = new SalaryHistory
                {
                    EmployeeId = 1,
                    OldSalary = 50000m,
                    NewSalary = 55000m,
                    Changed = DateTime.UtcNow
                };

                await context.SalaryHistories.AddAsync(salaryHistory);
                await context.SaveChangesAsync();
            }

            using (var context = new ApplicationDbContext(options))
            {
                var repository = new Salary_historyRepository(context);
                await repository.DeleteAsync(1);
            }

            using (var context = new ApplicationDbContext(options))
            {
                var result = await context.SalaryHistories.FindAsync(1);

                Assert.Null(result);
            }
        }

        [Fact]
        public async Task DeleteAsync_NonExistentEntity_NoExceptionThrown()
        {
            using var connection = new SqliteConnection("DataSource=:memory:");
            await connection.OpenAsync();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using (var context = new ApplicationDbContext(options))
            {
                await context.Database.EnsureCreatedAsync();
            }

            using (var context = new ApplicationDbContext(options))
            {
                var repository = new Salary_historyRepository(context);
                await repository.DeleteAsync(999);
            }

            using (var context = new ApplicationDbContext(options))
            {
                var result = await context.SalaryHistories.FindAsync(999);

                Assert.Null(result);
            }
        }
    }
}
