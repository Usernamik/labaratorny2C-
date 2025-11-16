using Marketing_agency7.Data;
using Marketing_agency7.Models;
using Microsoft.EntityFrameworkCore;

namespace Marketing_agency7.Services
{
    public class CreativeQueryService
    {
        private readonly AppDbContext _context;

        public CreativeQueryService(AppDbContext context)
        {
            _context = context;
        }

        public void ShowCreativesWithApprovals()
        {
            System.Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("\nКреативи з Затвердженями ");
            var creatives = _context.Creatives
                .Include(c => c.Approvals)
                .Include(c => c.Campaign)
                .ToList();

            foreach (var creative in creatives)
            {
                Console.WriteLine($"\nКреатив: {creative.FileName}");
                Console.WriteLine($"   Формат: {creative.Format}, Статус: {creative.Status}");
                Console.WriteLine($"   Кампанія: {creative.Campaign.Name}");

                foreach (var approval in creative.Approvals)
                {
                    Console.WriteLine($"     - Затвердження: {approval.Status} ({approval.StepDate:HH:mm})");
                }

            }

        }
        public void ShowCreativesByLegalStatus()
        {
            Console.WriteLine("\n Креативи по юридичному статусу");
            var creativesByLegal = _context.Creatives
                .GroupBy(c => c.LegalFlag)
                .Select(g => new {
                    Status = g.Key,
                    Count = g.Count(),
                    Files = g.Select(c => c.FileName).ToList()
                })
                .ToList();

            foreach (var group in creativesByLegal)
            {
                var icon = group.Status == "Зелений" ? "Green" : group.Status == "Жовтий" ? "Yellow" : "Red";
                Console.WriteLine($"\n   {icon} {group.Status}: {group.Count} креативів");
                foreach (var file in group.Files.Take(3)) // показуємо перші 3
                {
                    Console.WriteLine($"     - {file}");
                }
            }
        }
    }
}