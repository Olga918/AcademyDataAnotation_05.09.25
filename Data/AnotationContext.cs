using AcademyDataAnotation_05._09._25.Modeles;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace AcademyDataAnotation_05._09._25.Data
{
    public class AnotationContext : DbContext
    {
        public DbSet<Group> Groups { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Faculty> Faculties { get; set; }
        public DbSet<Teacher> Teachers { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"Server=COSMOS\SQLEXPRESS;Database=AcademyEfCore;Trusted_Connection=True;TrustServerCertificate=True;");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Налаштування для Groups
            modelBuilder.Entity<Group>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(10);
                entity.Property(e => e.Rating).IsRequired();
                entity.Property(e => e.Year).IsRequired();
                
                // Складений альтернативний ключ (Id, Name)
                entity.HasIndex(e => new { e.Id, e.Name }).IsUnique();
            });

            // Налаштування для Departments
            modelBuilder.Entity<Department>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Financing).HasColumnType("money").HasDefaultValue(0);
                
                // Унікальний індекс для Name
                entity.HasIndex(e => e.Name).IsUnique();
            });

            // Налаштування для Faculties
            modelBuilder.Entity<Faculty>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
                
                // Унікальний індекс для Name
                entity.HasIndex(e => e.Name).IsUnique();
            });

            // Налаштування для Teachers
            modelBuilder.Entity<Teacher>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Name).IsRequired();
                entity.Property(e => e.Surname).IsRequired();
                entity.Property(e => e.EmploymentDate).HasColumnType("date");
                entity.Property(e => e.Salary).HasColumnType("money");
                entity.Property(e => e.Premium).HasColumnType("money").HasDefaultValue(0);
                
                // Перевірка дати працевлаштування
                entity.HasCheckConstraint("CK_Teachers_EmploymentDate", 
                    "teachers_employment_date >= '1990-01-01'");
                
                // Перевірка зарплати
                entity.HasCheckConstraint("CK_Teachers_Salary", 
                    "teachers_salary > 0");
                
                // Перевірка надбавки
                entity.HasCheckConstraint("CK_Teachers_Premium", 
                    "teachers_premium >= 0");
                
                // Альтернативний ключ для Name
                entity.HasIndex(e => e.Name).IsUnique();
            });
        }
    }
}
