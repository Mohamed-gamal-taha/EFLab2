using Microsoft.EntityFrameworkCore;

namespace EFLab2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using (var context = new UniversityContext())
            {
                var clubs = context.Clubs
                    .AsNoTracking()                        
                    .Include(c => c.StudentClubs)
                      .ThenInclude(sc => sc.Student)     
                    .ToList();

                foreach (var club in clubs)
                {
                    Console.WriteLine($"{club.Name} ({club.Type})");

                    foreach (var sc in club.StudentClubs)
                    {
                        Console.WriteLine($"   - {sc.Student.Name}");
                    }
                }
            }
        }
    }
}
