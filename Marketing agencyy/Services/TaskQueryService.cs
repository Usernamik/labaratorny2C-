using Marketing_agency7.Data;
using Marketing_agency7.Models;
using Microsoft.EntityFrameworkCore;

namespace Marketing_agency7.Services
{
    public class TaskQueryService
    {
        private readonly AppDbContext _context;

        public TaskQueryService(AppDbContext context)
        {
            _context = context;
        }

        public void ShowHighPriorityTasks()
        {
            System.Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("\nГоловні задачі:");
            var tasks = _context.Tasks
                .Where(t => t.Priority == "Високий")
                .OrderBy(t => t.Deadline)
                .ToList();

            foreach (var task in tasks)
            {
                Console.WriteLine($"    {task.Name}");
                Console.WriteLine($"     Виконавець: {task.Assignee}");
                Console.WriteLine($"     Дедлайн: {task.Deadline:HH:mm}, Статус: {task.Status}");
            }
        }

        public void ShowTasksByStatus()
        {
            Console.WriteLine("\nЗадачі по статусах");
            var tasksByStatus = _context.Tasks
                .GroupBy(t => t.Status)
                .Select(g => new { Status = g.Key, Count = g.Count() })
                .ToList();

            foreach (var group in tasksByStatus)
            {
                Console.WriteLine($"   {group.Status}: {group.Count} задач");
            }
        }
        public void ShowOverdueTasks()
        {
            Console.WriteLine("\n Прострочені Задачі");
            var overdueTasks = _context.Tasks
                .Where(t => t.Deadline < DateTime.Now && t.Status != "Завершено")
                .OrderBy(t => t.Deadline)
                .ToList();

            if (!overdueTasks.Any())
            {
                Console.WriteLine("   Немає прострочених задач");
                return;
            }

            foreach (var task in overdueTasks)
            {
                Console.WriteLine($"    {task.Name}");
                Console.WriteLine($"     Виконавець: {task.Assignee}");
                Console.WriteLine($"     Просрочено: {(DateTime.Now - task.Deadline).Hours} год. тому");
            }
        }
    }
}