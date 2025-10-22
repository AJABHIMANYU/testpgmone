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
    /// Unit tests for the Dept_empRepository class, ensuring correct CRUD operations.
    /// </summary>
    public class Dept_empRepositoryTests
    {
        [Fact]
        public async Task GetByIdAsync_ExistingId_ReturnsEntity()
        {
            using var connection = new SqliteConnection("DataSource=:memory:");
            await connection.OpenAsync();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using (var context = new ApplicationDbContext(options))
            {
                await context.Database.EnsureCreatedAsync();

                var deptEmp = new DeptEmp { DepartmentName = "HR", Employees = "John, Jane" };
                await context.DeptEmps.AddAsync(deptEmp);
                await context.SaveChangesAsync();
            }

            using (var context = new ApplicationDbContext(options))
            {
                var repository = new Dept_empRepository(context);
                var result = await repository.GetByIdAsync("HR");

                Assert.NotNull(result);
                Assert.Equal("HR", result.DepartmentName);
                Assert.Equal("John, Jane", result.Employees);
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
                var repository = new Dept_empRepository(context);
                var result = await repository.GetByIdAsync("NonExistent");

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

                var deptEmps = new List<DeptEmp>
                {
                    new DeptEmp { DepartmentName = "HR", Employees = "John, Jane" },
                    new DeptEmp { DepartmentName = "IT", Employees = "Alice, Bob" }
                };

                await context.DeptEmps.AddRangeAsync(deptEmps);
                await context.SaveChangesAsync();
            }

            using (var context = new ApplicationDbContext(options))
            {
                var repository = new Dept_empRepository(context);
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
                var repository = new Dept_empRepository(context);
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
            }

            using (var context = new ApplicationDbContext(options))
            {
                var repository = new Dept_empRepository(context);
                var deptEmp = new DeptEmp { DepartmentName = "Finance", Employees = "Charlie, Dave" };

                await repository.AddAsync(deptEmp);

                var result = await context.DeptEmps.FindAsync("Finance");
                Assert.NotNull(result);
                Assert.Equal("Finance", result.DepartmentName);
                Assert.Equal("Charlie, Dave", result.Employees);
            }
        }

        [Fact]
        public async Task UpdateAsync_ExistingEntity_UpdatesSuccessfully()
        {
            using var connection = new SqliteConnection("DataSource=:memory:");
            await connection.OpenAsync();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using (var context = new ApplicationDbContext(options))
            {
                await context.Database.EnsureCreatedAsync();

                var deptEmp = new DeptEmp { DepartmentName = "Marketing", Employees = "Eve, Frank" };
                await context.DeptEmps.AddAsync(deptEmp);
                await context.SaveChangesAsync();
            }

            using (var context = new ApplicationDbContext(options))
            {
                var repository = new Dept_empRepository(context);
                var deptEmp = await repository.GetByIdAsync("Marketing");
                deptEmp.Employees = "Eve, Frank, Grace";

                await repository.UpdateAsync(deptEmp);

                var result = await context.DeptEmps.FindAsync("Marketing");
                Assert.NotNull(result);
                Assert.Equal("Eve, Frank, Grace", result.Employees);
            }
        }

        [Fact]
        public async Task UpdateAsync_NonExistentEntity_NoChangesMade()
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
                var repository = new Dept_empRepository(context);
                var deptEmp = new DeptEmp { DepartmentName = "NonExistent", Employees = "Nobody" };

                await repository.UpdateAsync(deptEmp);

                var result = await context.DeptEmps.FindAsync("NonExistent");
                Assert.Null(result);
            }
        }

        [Fact]
        public async Task DeleteAsync_ExistingEntity_RemovesSuccessfully()
        {
            using var connection = new SqliteConnection("DataSource=:memory:");
            await connection.OpenAsync();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using (var context = new ApplicationDbContext(options))
            {
                await context.Database.EnsureCreatedAsync();

                var deptEmp = new DeptEmp { DepartmentName = "Sales", Employees = "Hank, Ian" };
                await context.DeptEmps.AddAsync(deptEmp);
                await context.SaveChangesAsync();
            }

            using (var context = new ApplicationDbContext(options))
            {
                var repository = new Dept_empRepository(context);
                await repository.DeleteAsync("Sales");

                var result = await context.DeptEmps.FindAsync("Sales");
                Assert.Null(result);
            }
        }

        [Fact]
        public async Task DeleteAsync_NonExistentEntity_NoChangesMade()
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
                var repository = new Dept_empRepository(context);
                await repository.DeleteAsync("NonExistent");

                var result = await context.DeptEmps.FindAsync("NonExistent");
                Assert.Null(result);
            }
        }
    }
}
