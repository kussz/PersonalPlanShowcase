using Microsoft.EntityFrameworkCore;
using PersonalPlan.Data;
using PersonalPlan.Models;

namespace PersonalPlan.Data
{
    public class DatabaseInitializer
    {
        private readonly IDbContextFactory<AppDbContext> _dbFactory;
        private readonly ILogger<DatabaseInitializer> _logger;

        public DatabaseInitializer(
            IDbContextFactory<AppDbContext> dbFactory,
            ILogger<DatabaseInitializer> logger)
        {
            _dbFactory = dbFactory;
            _logger = logger;
        }

        public async Task<bool> InitializeAsync()
        {
            try
            {
                _logger.LogInformation("Инициализация базы данных...");

                await using var context = await _dbFactory.CreateDbContextAsync();

                // Проверяем и создаем таблицы, если они не существуют
                var created = await context.Database.EnsureCreatedAsync();

                if (created)
                {
                    _logger.LogInformation("База данных создана успешно");

                    // Добавляем тестовые данные при первом запуске
                    await SeedTestDataAsync(context);
                }
                else
                {
                    _logger.LogInformation("База данных уже существует");
                }

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка инициализации базы данных");
                return false;
            }
        }

        private async Task SeedTestDataAsync(AppDbContext context)
        {
            if (!await context.Plans.AnyAsync())
            {
                var plans = new[]
                {
                    new PersonalPlanPack(),
                    new PersonalPlanPack(),
                    new PersonalPlanPack()
                };

                await context.Plans.AddRangeAsync();
                await context.SaveChangesAsync();

                _logger.LogInformation("Добавлены тестовые заметки");
            }
        }
    }
}