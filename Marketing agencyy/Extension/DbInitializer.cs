using Marketing_agency7.Data;
using Marketing_agency7.Models;
using Microsoft.EntityFrameworkCore;

namespace Marketing_agency7
{
    public static class DbInitializer
    {
        public static void Initialize(AppDbContext context)
        {
            System.Console.OutputEncoding = System.Text.Encoding.UTF8;
            context.Database.EnsureCreated();

            // Перевіряємо, чи вже є дані
            if (context.Campaigns.Any())
            {
                return; // База вже заповнена
            }

            var campaigns = new Campaign[]
            {
                new Campaign {
                    Name = "Зимовий розпродаж 2024",
                    Client = "E-commerce магазин одягу",
                    Budget = 50000m,
                    StartDate = DateTime.Parse("2024-12-15"),
                    EndDate = DateTime.Parse("2024-12-31"),
                    Status = "Запущено",
                    Goal = "Продажі"
                },
                new Campaign {
                    Name = "Запуск нового продукту",
                    Client = "Tech Startup",
                    Budget = 75000m,
                    StartDate = DateTime.Parse("2024-11-01"),
                    EndDate = DateTime.Parse("2024-11-30"),
                    Status = "В роботі",
                    Goal = "Ліди"
                }
            };
            context.Campaigns.AddRange(campaigns);
            context.SaveChanges();

            var tasks = new Models.Task[]
            {
                new Models.Task {
                    Name = "Аналіз аудиторії",
                    Assignee = "Аналітик",
                    Deadline = DateTime.Parse("2024-12-15 11:00"),
                    Status = "Завершено",
                    Priority = "Високий",
                    CampaignId = campaigns[0].Id
                },
                new Models.Task {
                    Name = "Створення банерів",
                    Assignee = "Дизайнер",
                    Deadline = DateTime.Parse("2024-12-15 14:00"),
                    Status = "В роботі",
                    Priority = "Високий",
                    CampaignId = campaigns[0].Id
                },
                new Models.Task {
                    Name = "Написання текстів",
                    Assignee = "Копірайтер",
                    Deadline = DateTime.Parse("2024-12-15 12:00"),
                    Status = "На рев'ю",
                    Priority = "Середній",
                    CampaignId = campaigns[0].Id
                }
            };
            context.Tasks.AddRange(tasks);
            context.SaveChanges();

            var creatives = new Creative[]
            {
                new Creative {
                    FileName = "2024-12-15_зимовий-розпродаж_banner-1080x1080_v1.jpg",
                    Format = "Банер 1080x1080",
                    Version = "v1",
                    Status = "Затверджено",
                    LegalFlag = "Зелений",
                    CampaignId = campaigns[0].Id
                },
                new Creative {
                    FileName = "2024-12-15_зимовий-розпродаж_video-15sec_v2.mp4",
                    Format = "Відео 15 сек",
                    Version = "v2",
                    Status = "На затвердженні",
                    LegalFlag = "Жовтий",
                    CampaignId = campaigns[0].Id
                }
            };
            context.Creatives.AddRange(creatives);
            context.SaveChanges();
 
            var approvals = new Approval[]
            {
                new Approval {
                    ApprovalObject = "Креатив ",
                    ApproversChain = "Маркетинг-директор, Бренд-менеджер, Юрист",
                    Status = "Затверджено",
                    Comments = "Всі правки враховано",
                    StepDate = DateTime.Parse("2024-12-14 16:30"),
                    CampaignId = campaigns[0].Id,
                    CreativeId = creatives[0].Id
                },
                new Approval {
                    ApprovalObject = "Відео креатив",
                    ApproversChain = "Маркетинг-директор, Бренд-менеджер",
                    Status = "Очікується",
                    Comments = "Чекаємо на маркетинг-директора",
                    CampaignId = campaigns[0].Id,
                    CreativeId = creatives[1].Id
                }
            };
            context.Approvals.AddRange(approvals);
            context.SaveChanges();

            var blockers = new Blocker[]
            {
                new Blocker {
                    Description = "Чекаємо логін до аналітики Facebook",
                    Status = "Активний",
                    ResponsiblePerson = "Клієнт",
                    CreatedDate = DateTime.Parse("2024-12-14 09:00"),
                    CampaignId = campaigns[0].Id
                },
                new Blocker {
                    Description = "Чекаємо оплату інфлюенсеру",
                    Status = "Вирішено",
                    ResponsiblePerson = "Фінанси",
                    CreatedDate = DateTime.Parse("2024-12-13 14:20"),
                    ResolvedDate = DateTime.Parse("2024-12-14 10:15"),
                    CampaignId = campaigns[0].Id
                }
            };
            context.Blockers.AddRange(blockers);
            context.SaveChanges();
        }
    }
}