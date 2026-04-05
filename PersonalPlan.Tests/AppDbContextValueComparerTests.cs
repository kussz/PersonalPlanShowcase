using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using PersonalPlan.Data;
using PersonalPlan.Enums;

namespace PersonalPlan.Tests;

public class AppDbContextValueComparerTests
{
    [Fact]
    public void LeadershipWorkMutation_IsTrackedAndPersisted()
    {
        using var connection = new SqliteConnection("DataSource=:memory:");
        connection.Open();

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(connection)
            .Options;

        using (var initContext = new AppDbContext(options))
        {
            initContext.Database.EnsureCreated();
            var teacher = CreateAndSaveTeacher(initContext);
            var plan = TestDataFactory.CreatePlan();
            plan.TeacherInfoId = teacher.Id;

            initContext.Plans.Add(plan);
            initContext.SaveChanges();
        }

        using (var context = new AppDbContext(options))
        {
            var plan = context.Plans.Single();
            plan.LeadershipWork.Add("Организация собрания");

            context.ChangeTracker.DetectChanges();

            Assert.True(context.Entry(plan).Property(p => p.LeadershipWork).IsModified);
            context.SaveChanges();
        }

        using (var verifyContext = new AppDbContext(options))
        {
            var plan = verifyContext.Plans.Single();
            Assert.Contains("Организация собрания", plan.LeadershipWork);
        }
    }

    [Fact]
    public void MonthLoadMutation_IsTrackedAndPersisted()
    {
        using var connection = new SqliteConnection("DataSource=:memory:");
        connection.Open();

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(connection)
            .Options;

        using (var initContext = new AppDbContext(options))
        {
            initContext.Database.EnsureCreated();
            var teacher = CreateAndSaveTeacher(initContext);
            var plan = TestDataFactory.CreatePlan();
            plan.TeacherInfoId = teacher.Id;

            initContext.Plans.Add(plan);
            initContext.SaveChanges();
        }

        using (var context = new AppDbContext(options))
        {
            var plan = context.Plans.Single();
            plan.MonthLoad[Month.September].Load.Add(
                TestDataFactory.CreateLoadItem("Тестирование", "ИСИТ", 25, lectures: 4));

            context.ChangeTracker.DetectChanges();

            Assert.True(context.Entry(plan).Property(p => p.MonthLoad).IsModified);
            context.SaveChanges();
        }

        using (var verifyContext = new AppDbContext(options))
        {
            var plan = verifyContext.Plans.Single();
            Assert.Contains(
                plan.MonthLoad[Month.September].Load,
                item => item.Discipline == "Тестирование" && item.Lectures == 4);
        }
    }

    private static PersonalPlan.Models.TeacherInfo CreateAndSaveTeacher(AppDbContext context)
    {
        var teacher = new PersonalPlan.Models.TeacherInfo
        {
            FullName = "Тестовый Преподаватель Т. Т.",
            Department = "Информационные технологии",
            DepartmentHead = "Заведующий К. К."
        };

        context.Teachers.Add(teacher);
        context.SaveChanges();

        return teacher;
    }
}
