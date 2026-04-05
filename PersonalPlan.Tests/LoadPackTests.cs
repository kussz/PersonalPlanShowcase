using PersonalPlan.Enums;
using PersonalPlan.Models;

namespace PersonalPlan.Tests;

public class LoadPackTests
{
    [Fact]
    public void TotalLoad_ReturnsZeroItem_WhenLoadIsEmpty()
    {
        var pack = new LoadPack();

        var total = pack.TotalLoad;

        Assert.Equal(0, total.Total);
        Assert.Equal("Итого", total.Discipline);
        Assert.Equal(Faculty.None, total.Faculty);
    }

    [Fact]
    public void TotalLoad_SumsAllItems()
    {
        var pack = new LoadPack
        {
            Load =
            {
                new StudyLoadItem { Lectures = 4, Labs = 2, Faculty = Faculty.FAIS },
                new StudyLoadItem { Lectures = 6, Practices = 3, Faculty = Faculty.FAIS }
            }
        };

        var total = pack.TotalLoad;

        Assert.Equal(10, total.Lectures);
        Assert.Equal(2, total.Labs);
        Assert.Equal(3, total.Practices);
        Assert.Equal(15, total.Total);
    }

    [Fact]
    public void TotalLoad_SumsAllFourteenHourTypes()
    {
        var item = new StudyLoadItem
        {
            Lectures = 1, Labs = 1, Practices = 1, Consultations = 1, Exams = 1,
            Grades = 1, CourseWork = 1, CourseProject = 1, RGR = 1, Tests = 1,
            ManufacturingPractice = 1, Diploms = 1, Reviewing = 1, DEK = 1
        };
        var pack = new LoadPack { Load = { item } };

        var total = pack.TotalLoad;

        Assert.Equal(14, total.Total);
    }
}
