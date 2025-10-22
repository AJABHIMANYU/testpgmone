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
    /// Unit tests for the StudentsRepository class, ensuring correct CRUD operations using an in-memory SQLite database.
    /// </summary>
    public class StudentsRepositoryTests
    {
        [Fact]
        public async Task GetByIdAsync_ExistingId_ReturnsCorrectEntity()
        {
            using (var connection = new SqliteConnection("DataSource=:memory:"))
            {
                await connection.OpenAsync();

                var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                    .UseSqlite(connection)
                    .Options;

                using (var context = new ApplicationDbContext(options))
                {
                    await context.Database.EnsureCreatedAsync();

                    var student = new Student { Admno = 1, Name = "John Doe", Marks = "85,90,95" };
                    await context.Students.AddAsync(student);
                    await context.SaveChangesAsync();

                    var repository = new StudentsRepository(context);

                    var result = await repository.GetByIdAsync(1);

                    Assert.NotNull(result);
                    Assert.Equal(1, result.Admno);
                    Assert.Equal("John Doe", result.Name);
                    Assert.Equal("85,90,95", result.Marks);
                }
            }
        }

        [Fact]
        public async Task GetByIdAsync_NonExistentId_ReturnsNull()
        {
            using (var connection = new SqliteConnection("DataSource=:memory:"))
            {
                await connection.OpenAsync();

                var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                    .UseSqlite(connection)
                    .Options;

                using (var context = new ApplicationDbContext(options))
                {
                    await context.Database.EnsureCreatedAsync();

                    var repository = new StudentsRepository(context);

                    var result = await repository.GetByIdAsync(999);

                    Assert.Null(result);
                }
            }
        }

        [Fact]
        public async Task GetAllAsync_MultipleEntities_ReturnsAllEntities()
        {
            using (var connection = new SqliteConnection("DataSource=:memory:"))
            {
                await connection.OpenAsync();

                var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                    .UseSqlite(connection)
                    .Options;

                using (var context = new ApplicationDbContext(options))
                {
                    await context.Database.EnsureCreatedAsync();

                    var students = new List<Student>
                    {
                        new Student { Admno = 1, Name = "John Doe", Marks = "85,90,95" },
                        new Student { Admno = 2, Name = "Jane Smith", Marks = "88,92,96" }
                    };

                    await context.Students.AddRangeAsync(students);
                    await context.SaveChangesAsync();

                    var repository = new StudentsRepository(context);

                    var result = await repository.GetAllAsync();

                    Assert.Equal(2, result.Count());
                }
            }
        }

        [Fact]
        public async Task GetAllAsync_EmptyDatabase_ReturnsEmptyCollection()
        {
            using (var connection = new SqliteConnection("DataSource=:memory:"))
            {
                await connection.OpenAsync();

                var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                    .UseSqlite(connection)
                    .Options;

                using (var context = new ApplicationDbContext(options))
                {
                    await context.Database.EnsureCreatedAsync();

                    var repository = new StudentsRepository(context);

                    var result = await repository.GetAllAsync();

                    Assert.Empty(result);
                }
            }
        }

        [Fact]
        public async Task AddAsync_ValidEntity_PersistsSuccessfully()
        {
            using (var connection = new SqliteConnection("DataSource=:memory:"))
            {
                await connection.OpenAsync();

                var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                    .UseSqlite(connection)
                    .Options;

                using (var context = new ApplicationDbContext(options))
                {
                    await context.Database.EnsureCreatedAsync();

                    var repository = new StudentsRepository(context);

                    var student = new Student { Admno = 1, Name = "John Doe", Marks = "85,90,95" };
                    await repository.AddAsync(student);

                    var result = await context.Students.FindAsync(1);

                    Assert.NotNull(result);
                    Assert.Equal("John Doe", result.Name);
                    Assert.Equal("85,90,95", result.Marks);
                }
            }
        }

        [Fact]
        public async Task UpdateAsync_ExistingEntity_ChangesPersist()
        {
            using (var connection = new SqliteConnection("DataSource=:memory:"))
            {
                await connection.OpenAsync();

                var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                    .UseSqlite(connection)
                    .Options;

                using (var context = new ApplicationDbContext(options))
                {
                    await context.Database.EnsureCreatedAsync();

                    var student = new Student { Admno = 1, Name = "John Doe", Marks = "85,90,95" };
                    await context.Students.AddAsync(student);
                    await context.SaveChangesAsync();

                    var repository = new StudentsRepository(context);

                    student.Name = "John Updated";
                    student.Marks = "90,95,100";
                    await repository.UpdateAsync(student);

                    var result = await context.Students.FindAsync(1);

                    Assert.NotNull(result);
                    Assert.Equal("John Updated", result.Name);
                    Assert.Equal("90,95,100", result.Marks);
                }
            }
        }

        [Fact]
        public async Task UpdateAsync_NonExistentEntity_NoChangesPersist()
        {
            using (var connection = new SqliteConnection("DataSource=:memory:"))
            {
                await connection.OpenAsync();

                var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                    .UseSqlite(connection)
                    .Options;

                using (var context = new ApplicationDbContext(options))
                {
                    await context.Database.EnsureCreatedAsync();

                    var repository = new StudentsRepository(context);

                    var student = new Student { Admno = 999, Name = "Non Existent", Marks = "0,0,0" };
                    await repository.UpdateAsync(student);

                    var result = await context.Students.FindAsync(999);

                    Assert.Null(result);
                }
            }
        }

        [Fact]
        public async Task DeleteAsync_ExistingEntity_RemovedFromDatabase()
        {
            using (var connection = new SqliteConnection("DataSource=:memory:"))
            {
                await connection.OpenAsync();

                var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                    .UseSqlite(connection)
                    .Options;

                using (var context = new ApplicationDbContext(options))
                {
                    await context.Database.EnsureCreatedAsync();

                    var student = new Student { Admno = 1, Name = "John Doe", Marks = "85,90,95" };
                    await context.Students.AddAsync(student);
                    await context.SaveChangesAsync();

                    var repository = new StudentsRepository(context);

                    await repository.DeleteAsync(1);

                    var result = await context.Students.FindAsync(1);

                    Assert.Null(result);
                }
            }
        }

        [Fact]
        public async Task DeleteAsync_NonExistentEntity_NoChangesPersist()
        {
            using (var connection = new SqliteConnection("DataSource=:memory:"))
            {
                await connection.OpenAsync();

                var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                    .UseSqlite(connection)
                    .Options;

                using (var context = new ApplicationDbContext(options))
                {
                    await context.Database.EnsureCreatedAsync();

                    var repository = new StudentsRepository(context);

                    await repository.DeleteAsync(999);

                    var result = await context.Students.FindAsync(999);

                    Assert.Null(result);
                }
            }
        }
    }
}
