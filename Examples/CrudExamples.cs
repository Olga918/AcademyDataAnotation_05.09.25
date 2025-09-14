using AcademyDataAnotation_05._09._25.Data;
using AcademyDataAnotation_05._09._25.Modeles;

namespace AcademyDataAnotation_05._09._25.Examples
{
    public class CrudExamples
    {
        public static async Task RunExamplesAsync()
        {
            using var context = new AnotationContext();
            var service = new AcademyService(context);

            // INSERT - Додавання даних
            Console.WriteLine("=== INSERT ===");
            await service.SeedDataAsync();
            Console.WriteLine("Тестові дані додано!");

            // SELECT - Читання даних
            Console.WriteLine("\n=== SELECT ===");
            
            var groups = await service.GetAllGroupsAsync();
            var departments = await service.GetAllDepartmentsAsync();
            var faculties = await service.GetAllFacultiesAsync();
            var teachers = await service.GetAllTeachersAsync();

            Console.WriteLine("Групи:");
            foreach (var g in groups)
                Console.WriteLine($"ID: {g.Id}, Назва: {g.Name}, Рейтинг: {g.Rating}, Курс: {g.Year}");

            Console.WriteLine("\nКафедри:");
            foreach (var d in departments)
                Console.WriteLine($"ID: {d.Id}, Назва: {d.Name}, Фінансування: {d.Financing}");

            Console.WriteLine("\nФакультети:");
            foreach (var f in faculties)
                Console.WriteLine($"ID: {f.Id}, Назва: {f.Name}");

            Console.WriteLine("\nВикладачі:");
            foreach (var t in teachers)
                Console.WriteLine($"ID: {t.Id}, Ім'я: {t.Name} {t.Surname}, Зарплата: {t.Salary}, Надбавка: {t.Premium}");

            // UPDATE - Оновлення даних
            Console.WriteLine("\n=== UPDATE ===");
            
            if (groups.Any())
            {
                var success = await service.UpdateGroupAsync(groups.First().Id, "IT-21-UPDATED", 5, 3);
                Console.WriteLine($"Групу оновлено: {success}");
            }

            if (teachers.Any())
            {
                var teacher = teachers.First();
                var success = await service.UpdateTeacherAsync(teacher.Id, teacher.Name, teacher.Surname, teacher.Salary + 1000, teacher.Premium + 200);
                Console.WriteLine($"Викладача оновлено: {success}");
            }

            // DELETE - Видалення даних
            Console.WriteLine("\n=== DELETE ===");
            
            if (groups.Count > 1)
            {
                var lastGroup = groups.Last();
                var success = await service.DeleteGroupAsync(lastGroup.Id);
                Console.WriteLine($"Групу видалено: {success}");
            }

            if (teachers.Count > 1)
            {
                var lastTeacher = teachers.Last();
                var success = await service.DeleteTeacherAsync(lastTeacher.Id);
                Console.WriteLine($"Викладача видалено: {success}");
            }

            // Фінальний SELECT
            Console.WriteLine("\n=== ФІНАЛЬНИЙ SELECT ===");
            var finalGroups = await service.GetAllGroupsAsync();
            var finalTeachers = await service.GetAllTeachersAsync();
            
            Console.WriteLine($"Залишилось груп: {finalGroups.Count}");
            Console.WriteLine($"Залишилось викладачів: {finalTeachers.Count}");
        }
    }
}
