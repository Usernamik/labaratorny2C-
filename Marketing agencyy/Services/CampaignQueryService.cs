using Marketing_agency7.Data;
using Marketing_agency7.Models;
using Microsoft.EntityFrameworkCore;

namespace Marketing_agency7.Services
{
    public class CampaignQueryService
    {
        private readonly AppDbContext _context;

        public CampaignQueryService(AppDbContext context)
        {
            _context = context;
        }

        public void ShowCampaignsWithTasks()
        {
            System.Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("\nКампанії з задачами");
            var campaigns = _context.Campaigns
                .Include(c => c.Tasks)
                .Include(c => c.Creatives)
                .ToList();

            foreach (var campaign in campaigns)
            {
                Console.WriteLine($"\n Кампанія: {campaign.Name}");
                Console.WriteLine($"   Статус: {campaign.Status}, Бюджет: {campaign.Budget} грн");
                Console.WriteLine($"   Задачі: {campaign.Tasks.Count} шт.");
                foreach (var task in campaign.Tasks)
                {
                    Console.WriteLine($"     - {task.Name} ({task.Assignee}) - {task.Status}");
                }
            }
        }

        public void ShowCampaignStatistics()
        {
            Console.WriteLine("\nСтатистика кампаній");
            var totalCampaigns = _context.Campaigns.Count();
            var averageBudget = _context.Campaigns.Average(c => c.Budget);
            var activeCampaigns = _context.Campaigns.Count(c => c.Status == "Запущено" || c.Status == "В роботі");

            Console.WriteLine($"   Всього кампаній: {totalCampaigns}");
            Console.WriteLine($"   Активних: {activeCampaigns}");
            Console.WriteLine($"   Середній бюджет: {averageBudget:F2} грн");


        }
        public void ShowCampaignsWithBlockers()
        {
            Console.WriteLine("\nКампанії з блокерами");
            var campaigns = _context.Campaigns
                .Include(c => c.Blockers)
                .Where(c => c.Blockers.Any())
                .ToList();

            foreach (var campaign in campaigns)
            {
                Console.WriteLine($"\n Кампанія: {campaign.Name}");
                foreach (var blocker in campaign.Blockers)
                {
                    var statusIcon = blocker.Status == "Активний" ? "ТАК" : "НІ" ;
                    Console.WriteLine($"   {statusIcon} {blocker.Description}");
                    Console.WriteLine($"     Відповідальний: {blocker.ResponsiblePerson}, Статус: {blocker.Status}");
                }
            }
        }
    }
}