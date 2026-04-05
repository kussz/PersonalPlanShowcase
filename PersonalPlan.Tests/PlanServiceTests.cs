using PersonalPlan.Models;
using PersonalPlan.Services;

namespace PersonalPlan.Tests;

public class PlanServiceTests
{
    [Fact]
    public void CreateEmptyPlan_InitializesPlanAndCopiesTeacherData()
    {
        var service = new PlanService(dbFactory: null!);
        var masterProfile = new TeacherInfo
        {
            Id = 42,
            FullName = "Петров Петр Петрович",
            Department = "Информационные технологии",
            DepartmentHead = "Иванов И. И.",
            Position = "Доцент",
            AcademicTitle = "к.т.н.",
            AcademicDegree = "Доцент"
        };

        var plan = service.CreateEmptyPlan("user-1", masterProfile);

        Assert.Equal("user-1", plan.UserId);
        Assert.Equal(42, plan.TeacherInfoId);
        var expectedYear = DateTime.Now.Year - (DateTime.Now.Month < 8 ? 1 : 0);
        Assert.Equal(expectedYear, plan.StartYear);
        Assert.Equal(11, plan.MonthLoad.Count);
        Assert.Equal(11, plan.MonthFactLoad.Count);

        Assert.NotNull(plan.Teacher);
        Assert.NotSame(masterProfile, plan.Teacher);
        Assert.Equal(masterProfile.FullName, plan.Teacher.FullName);
        Assert.Equal(masterProfile.Department, plan.Teacher.Department);
    }
}
