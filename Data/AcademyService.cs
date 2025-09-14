using AcademyDataAnotation_05._09._25.Modeles;
using Microsoft.EntityFrameworkCore;

namespace AcademyDataAnotation_05._09._25.Data
{
    public class AcademyService
    {
        private readonly AnotationContext _context;

        public AcademyService(AnotationContext context)
        {
            _context = context;
        }

        // INSERT операції
        public async Task AddGroupAsync(string name, int rating, int year)
        {
            var group = new Group { Name = name, Rating = rating, Year = year };
            _context.Groups.Add(group);
            await _context.SaveChangesAsync();
        }

        public async Task AddDepartmentAsync(string name, decimal financing)
        {
            var department = new Department { Name = name, Financing = financing };
            _context.Departments.Add(department);
            await _context.SaveChangesAsync();
        }

        public async Task AddFacultyAsync(string name)
        {
            var faculty = new Faculty { Name = name };
            _context.Faculties.Add(faculty);
            await _context.SaveChangesAsync();
        }

        public async Task AddTeacherAsync(string name, string surname, DateTime employmentDate, decimal salary, decimal premium)
        {
            var teacher = new Teacher 
            { 
                Name = name, 
                Surname = surname, 
                EmploymentDate = employmentDate, 
                Salary = salary, 
                Premium = premium 
            };
            _context.Teachers.Add(teacher);
            await _context.SaveChangesAsync();
        }

        // SELECT операції
        public async Task<List<Group>> GetAllGroupsAsync()
        {
            return await _context.Groups.ToListAsync();
        }

        public async Task<List<Department>> GetAllDepartmentsAsync()
        {
            return await _context.Departments.ToListAsync();
        }

        public async Task<List<Faculty>> GetAllFacultiesAsync()
        {
            return await _context.Faculties.ToListAsync();
        }

        public async Task<List<Teacher>> GetAllTeachersAsync()
        {
            return await _context.Teachers.ToListAsync();
        }

        public async Task<Group?> GetGroupByIdAsync(int id)
        {
            return await _context.Groups.FindAsync(id);
        }

        public async Task<Teacher?> GetTeacherByIdAsync(int id)
        {
            return await _context.Teachers.FindAsync(id);
        }

        // UPDATE операції
        public async Task<bool> UpdateGroupAsync(int id, string name, int rating, int year)
        {
            var group = await _context.Groups.FindAsync(id);
            if (group == null) return false;

            group.Name = name;
            group.Rating = rating;
            group.Year = year;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> UpdateTeacherAsync(int id, string name, string surname, decimal salary, decimal premium)
        {
            var teacher = await _context.Teachers.FindAsync(id);
            if (teacher == null) return false;

            teacher.Name = name;
            teacher.Surname = surname;
            teacher.Salary = salary;
            teacher.Premium = premium;
            await _context.SaveChangesAsync();
            return true;
        }

        // DELETE операції
        public async Task<bool> DeleteGroupAsync(int id)
        {
            var group = await _context.Groups.FindAsync(id);
            if (group == null) return false;

            _context.Groups.Remove(group);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteTeacherAsync(int id)
        {
            var teacher = await _context.Teachers.FindAsync(id);
            if (teacher == null) return false;

            _context.Teachers.Remove(teacher);
            await _context.SaveChangesAsync();
            return true;
        }

        // Додаткові методи для роботи з даними
        public async Task SeedDataAsync()
        {
            // Додаємо тестові дані
            await AddGroupAsync("IT-21", 4, 2);
            await AddGroupAsync("CS-22", 5, 1);
            
            await AddDepartmentAsync("Computer Science", 50000);
            await AddDepartmentAsync("Mathematics", 30000);
            
            await AddFacultyAsync("Engineering");
            await AddFacultyAsync("Science");
            
            await AddTeacherAsync("Ivan", "Petrov", new DateTime(2020, 9, 1), 5000, 500);
            await AddTeacherAsync("Maria", "Ivanova", new DateTime(2019, 3, 15), 6000, 800);
        }
    }
}
