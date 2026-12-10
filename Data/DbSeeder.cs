using FactoryDashboard.Models;

namespace FactoryDashboard.Data;

public static class DbSeeder
{
    public static async Task SeedProductionLogsAsync(AppDbContext context)
    {
        if (context.ProductionLogs.Any()) return; 

        var random = new Random();
        var workstations = context.Workstations.ToList();
        if (!workstations.Any()) return;

        var logs = new List<ProductionLog>();
        var startDate = DateTime.Today.AddDays(-30);

        for (int i = 0; i < 5000; i++)
        {
            var ws = workstations[random.Next(workstations.Count)];
            var produced = random.Next(50, 500);
            var defective = random.Next(0, 30);

            logs.Add(new ProductionLog
            {
                WorkstationId = ws.Id,
                LogDate = i < 100 ? DateTime.Today : startDate.AddDays(random.Next(30)),
                Shift = random.Next(1, 4), // 1, 2, 3
                ProducedUnits = produced,
                DefectiveUnits = defective,
                Notes = "Seed data for AI model",
                CreatedAt = DateTime.Now,
                Temperature = Math.Round(70.0 + random.NextDouble() * 30, 1),
                Pressure = Math.Round(1.0 + random.NextDouble() * 2, 2),
                MixingTime = random.Next(15, 60),
                BatchSize = random.Next(100, 1000),
                RawMaterialQualityIndex = Math.Round(60.0 + random.NextDouble() * 40, 1)
            });
        }

        context.ProductionLogs.AddRange(logs);
        await context.SaveChangesAsync();
    }
}