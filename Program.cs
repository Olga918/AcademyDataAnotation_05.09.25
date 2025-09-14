using AcademyDataAnotation_05._09._25.Examples;

namespace AcademyDataAnotation_05._09._25
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("База даних Академія готова!");
            Console.WriteLine("Для демонстрації CRUD операцій розкоментуйте наступний рядок:");
            Console.WriteLine("// await CrudExamples.RunExamplesAsync();");

            
            await CrudExamples.RunExamplesAsync();
        }
    }
}
