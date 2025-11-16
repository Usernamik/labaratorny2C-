using Marketing_agency7;
using Marketing_agency7.Data;
using Marketing_agency7.Services;

// Ініціалізація бази
using var context = new AppDbContext();
DbInitializer.Initialize(context);

// Створення сервісів
var campaignService = new CampaignQueryService(context);
var taskService = new TaskQueryService(context);
var creativeService = new CreativeQueryService(context);

Console.WriteLine(" Маркетингове агенство\n");

// Виклик сервісів
campaignService.ShowCampaignsWithTasks();
campaignService.ShowCampaignStatistics();

taskService.ShowHighPriorityTasks();
taskService.ShowTasksByStatus();

creativeService.ShowCreativesWithApprovals();
campaignService.ShowCampaignsWithBlockers();
taskService.ShowOverdueTasks();
creativeService.ShowCreativesByLegalStatus();

