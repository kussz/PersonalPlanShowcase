using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using PersonalPlan.Data;
using PersonalPlan.Enums;
using PersonalPlan.Models;
using PersonalPlan.Services;

namespace PersonalPlan.Tests;

public class PlanServicePersistenceTests
{
    [Fact]
    public async Task SavePlanAsync_AddsPlanWithScheduleAndTeacher()
    {
        using var connection = CreateOpenConnection();
        var factory = CreateFactory(connection);
        var service = new PlanService(factory);
        var teacher = SeedTeacher(factory);

        var plan = TestDataFactory.CreatePlan();
        plan.UserId = "user-1";
        plan.StartYear = 2024;
        plan.TeacherInfoId = teacher.Id;
        plan.Teacher = teacher;
        plan.ScheduleItems = new List<ScheduleItem>
        {
            new ScheduleItem
            {
                Discipline = "Math",
                Speciality = "CS-1",
                WorkType = StudyWorkType.Lecture,
                DayOfWeek = DayOfWeek.Monday,
                Frequency = ScheduleFrequency.EveryWeek,
                Hours = 2,
                IsAutumn = true
            }
        };

        await service.SavePlanAsync(plan);

        var plans = await service.GetUserPlansAsync("user-1");

        var saved = Assert.Single(plans);
        Assert.True(saved.Id > 0);
        Assert.Equal(2024, saved.StartYear);
        Assert.Single(saved.ScheduleItems);
        Assert.Equal("Math", saved.ScheduleItems[0].Discipline);
        Assert.Equal(plan.Teacher.FullName, saved.Teacher.FullName);
    }

    [Fact]
    public async Task GetUserPlansAsync_ReturnsPlansInDescendingOrder()
    {
        using var connection = CreateOpenConnection();
        var factory = CreateFactory(connection);
        var service = new PlanService(factory);
        var teacher = SeedTeacher(factory);

        var older = TestDataFactory.CreatePlan();
        older.UserId = "user-2";
        older.StartYear = 2023;
        older.TeacherInfoId = teacher.Id;
        older.Teacher = teacher;

        var newer = TestDataFactory.CreatePlan();
        newer.UserId = "user-2";
        newer.StartYear = 2025;
        newer.TeacherInfoId = teacher.Id;
        newer.Teacher = teacher;

        await service.SavePlanAsync(older);
        await service.SavePlanAsync(newer);

        var plans = await service.GetUserPlansAsync("user-2");

        Assert.Equal(2, plans.Count);
        Assert.Equal(2025, plans[0].StartYear);
        Assert.Equal(2023, plans[1].StartYear);
    }

    [Fact]
    public async Task SavePlanAsync_UpdatesExistingPlan()
    {
        using var connection = CreateOpenConnection();
        var factory = CreateFactory(connection);
        var service = new PlanService(factory);
        var teacher = SeedTeacher(factory);

        var plan = TestDataFactory.CreatePlan();
        plan.UserId = "user-3";
        plan.StartYear = 2024;
        plan.TeacherInfoId = teacher.Id;
        plan.Teacher = teacher;

        await service.SavePlanAsync(plan);

        plan.StartYear = 2026;
        plan.Teacher.Department = "Updated Department";

        await service.SavePlanAsync(plan);

        var plans = await service.GetUserPlansAsync("user-3");
        var saved = Assert.Single(plans);

        Assert.Equal(2026, saved.StartYear);
        Assert.Equal("Updated Department", saved.Teacher.Department);
    }

    [Fact]
    public async Task DeletePlanAsync_RemovesPlan()
    {
        using var connection = CreateOpenConnection();
        var factory = CreateFactory(connection);
        var service = new PlanService(factory);
        var teacher = SeedTeacher(factory);

        var plan = TestDataFactory.CreatePlan();
        plan.UserId = "user-4";
        plan.TeacherInfoId = teacher.Id;
        plan.Teacher = teacher;

        await service.SavePlanAsync(plan);

        await service.DeletePlanAsync(plan.Id);

        var plans = await service.GetUserPlansAsync("user-4");
        Assert.Empty(plans);
    }

    private static SqliteConnection CreateOpenConnection()
    {
        var connection = new SqliteConnection("DataSource=:memory:");
        connection.Open();
        return connection;
    }

    private static IDbContextFactory<AppDbContext> CreateFactory(SqliteConnection connection)
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(connection)
            .Options;

        using (var context = new AppDbContext(options))
        {
            context.Database.EnsureCreated();
        }

        return new TestDbContextFactory(options);
    }

    private static TeacherInfo SeedTeacher(IDbContextFactory<AppDbContext> factory)
    {
        using var context = factory.CreateDbContext();
        var teacher = new TeacherInfo
        {
            FullName = "Test Teacher Name",
            Department = "Test Department",
            DepartmentHead = "Test Head",
            Faculty = Faculty.FAIS,
            Position = "Доцент",
            AcademicTitle = "к.т.н.",
            AcademicDegree = "Доцент"
        };

        context.Teachers.Add(teacher);
        context.SaveChanges();

        return teacher;
    }

    private sealed class TestDbContextFactory : IDbContextFactory<AppDbContext>
    {
        private readonly DbContextOptions<AppDbContext> _options;

        public TestDbContextFactory(DbContextOptions<AppDbContext> options)
        {
            _options = options;
        }

        public AppDbContext CreateDbContext()
        {
            return new AppDbContext(_options);
        }

        public Task<AppDbContext> CreateDbContextAsync(CancellationToken cancellationToken = default)
        {
            return Task.FromResult(new AppDbContext(_options));
        }
    }
}
