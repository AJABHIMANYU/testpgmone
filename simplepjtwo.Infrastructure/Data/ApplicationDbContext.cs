using Microsoft.EntityFrameworkCore;

namespace simplepjtwo.Infrastructure.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Dept_emp> Dept_emps { get; set; }
        public DbSet<Salary_history> Salary_histories { get; set; }
        public DbSet<Students> Students { get; set; }
        public DbSet<Employees_log> Employees_logs { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Map entities to tables
            modelBuilder.Entity<Dept_emp>().ToTable("dept_emp");
            modelBuilder.Entity<Salary_history>().ToTable("salary_history");
            modelBuilder.Entity<Students>().ToTable("students");
            modelBuilder.Entity<Employees_log>().ToTable("employees_log");

            // Relationships
            modelBuilder.Entity<Salary_history>()
                .HasOne<Employee>()
                .WithMany()
                .HasForeignKey(sh => sh.EmployeeId);

            modelBuilder.Entity<Dept_emp>()
                .HasOne<Department>()
                .WithMany()
                .HasForeignKey(de => de.DepartmentId);

            modelBuilder.Entity<Employees_log>()
                .HasOne<Employee>()
                .WithMany()
                .HasForeignKey(el => el.EmployeeId);
        }
    }
}