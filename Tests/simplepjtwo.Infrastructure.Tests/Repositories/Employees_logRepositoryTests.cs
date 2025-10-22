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
    /// Tests for the Employees_logRepository to ensure correct CRUD operations.
    /// </summary>
    public class Employees_logRepositoryTests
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

                var log = new EmployeesLog { EmployeeId = 1, TDate = DateTime.UtcNow, TType = 'A', TUser = "User1" };
                await context.EmployeesLogs.AddAsync(log);
                await context.SaveChangesAsync();
            }

            using (var context = new ApplicationDbContext(options))
            {
                var repository = new Employees_logRepository(context);
                var result = await repository.GetByIdAsync(1);

                Assert.NotNull(result);
                Assert.Equal(1, result.EmployeeId);
                Assert.Equal('A', result.TType);
                Assert.Equal("User1", result.TUser);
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
                var repository = new Employees_logRepository(context);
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

                var logs = new List<EmployeesLog>
                {
                    new EmployeesLog { EmployeeId = 1, TDate = DateTime.UtcNow, TType = 'A', TUser = "User1" },
                    new EmployeesLog { EmployeeId = 2, TDate = DateTime.UtcNow, TType = 'B', TUser = "User2" }
                };

                await context.EmployeesLogs.AddRangeAsync(logs);
                await context.SaveChangesAsync();
            }

            using (var context = new ApplicationDbContext(options))
            {
                var repository = new Employees_logRepository(context);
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
                var repository = new Employees_logRepository(context);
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

                var log = new EmployeesLog { EmployeeId = 1, TDate = DateTime.UtcNow, TType = 'A', TUser = "User1" };
                var repository = new Employees_logRepository(context);
                await repository.AddAsync(log);
            }

            using (var context = new ApplicationDbContext(options))
            {
                var log = await context.EmployeesLogs.FindAsync(1);
                Assert.NotNull(log);
                Assert.Equal(1, log.EmployeeId);
                Assert.Equal('A', log.TType);
                Assert.Equal("User1", log.TUser);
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

                var log = new EmployeesLog { EmployeeId = 1, TDate = DateTime.UtcNow, TType = 'A', TUser = "User1" };
                await context.EmployeesLogs.AddAsync(log);
                await context.SaveChangesAsync();
            }

            using (var context = new ApplicationDbContext(options))
            {
                var repository = new Employees_logRepository(context);
                var log = await repository.GetByIdAsync(1);
                log.TType = 'B';
                log.TUser = "User2";
                await repository.UpdateAsync(log);
            }

            using (var context = new ApplicationDbContext(options))
            {
                var log = await context.EmployeesLogs.FindAsync(1);
                Assert.NotNull(log);
                Assert.Equal('B', log.TType);
                Assert.Equal("User2", log.TUser);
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

                var log = new EmployeesLog { EmployeeId = 1, TDate = DateTime.UtcNow, TType = 'A', TUser = "User1" };
                await context.EmployeesLogs.AddAsync(log);
                await context.SaveChangesAsync();
            }

            using (var context = new ApplicationDbContext(options))
            {
                var repository = new Employees_logRepository(context);
                await repository.DeleteAsync(1);
            }

            using (var context = new ApplicationDbContext(options))
            {
                var log = await context.EmployeesLogs.FindAsync(1);
                Assert.Null(log);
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
                var repository = new Employees_logRepository(context);
                await repository.DeleteAsync(999);
            }

            // No exception should be thrown, and the test should pass.
        }
    }
}
