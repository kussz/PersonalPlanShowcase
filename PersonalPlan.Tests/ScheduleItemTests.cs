using PersonalPlan.Enums;
using PersonalPlan.Models;

namespace PersonalPlan.Tests;

public class ScheduleItemTests
{
    private static ScheduleItem MakeItem(StudyWorkType workType, string discipline = "Math", string speciality = "CS-1") =>
        new ScheduleItem { Discipline = discipline, Speciality = speciality, WorkType = workType };

    [Fact]
    public void IsMatchingLoadItem_ReturnsTrue_WhenDisciplineSpecialityAndLectureHoursMatch()
    {
        var item = MakeItem(StudyWorkType.Lecture);
        var load = new StudyLoadItem { Discipline = "Math", Speciality = "CS-1", Lectures = 10 };

        Assert.True(item.IsMatchingLoadItem(load));
    }

    [Fact]
    public void IsMatchingLoadItem_ReturnsFalse_WhenDisciplineDiffers()
    {
        var item = MakeItem(StudyWorkType.Lecture, discipline: "Math");
        var load = new StudyLoadItem { Discipline = "Physics", Speciality = "CS-1", Lectures = 10 };

        Assert.False(item.IsMatchingLoadItem(load));
    }

    [Fact]
    public void IsMatchingLoadItem_ReturnsFalse_WhenSpecialitiesDoNotOverlap()
    {
        var item = MakeItem(StudyWorkType.Lecture, speciality: "CS-1");
        var load = new StudyLoadItem { Discipline = "Math", Speciality = "CS-2", Lectures = 10 };

        Assert.False(item.IsMatchingLoadItem(load));
    }

    [Fact]
    public void IsMatchingLoadItem_ReturnsTrue_WhenSpecialitiesPartiallyOverlap()
    {
        var item = MakeItem(StudyWorkType.Lecture, speciality: "CS-1");
        var load = new StudyLoadItem { Discipline = "Math", Speciality = "CS-1, CS-2", Lectures = 10 };

        Assert.True(item.IsMatchingLoadItem(load));
    }

    [Fact]
    public void IsMatchingLoadItem_ReturnsFalse_WhenLecturesIsZero()
    {
        var item = MakeItem(StudyWorkType.Lecture);
        var load = new StudyLoadItem { Discipline = "Math", Speciality = "CS-1", Lectures = 0 };

        Assert.False(item.IsMatchingLoadItem(load));
    }

    [Fact]
    public void IsMatchingLoadItem_ReturnsTrue_ForLaboratoryWorkTypeWithNonZeroLabs()
    {
        var item = MakeItem(StudyWorkType.Laboratory);
        var load = new StudyLoadItem { Discipline = "Math", Speciality = "CS-1", Labs = 8 };

        Assert.True(item.IsMatchingLoadItem(load));
    }

    [Fact]
    public void IsMatchingLoadItem_ReturnsFalse_WhenLabsIsZeroForLaboratoryType()
    {
        var item = MakeItem(StudyWorkType.Laboratory);
        var load = new StudyLoadItem { Discipline = "Math", Speciality = "CS-1", Labs = 0 };

        Assert.False(item.IsMatchingLoadItem(load));
    }

    [Fact]
    public void IsMatchingLoadItem_ReturnsTrue_ForPracticeWorkTypeWithNonZeroPractices()
    {
        var item = MakeItem(StudyWorkType.Practice);
        var load = new StudyLoadItem { Discipline = "Math", Speciality = "CS-1", Practices = 6 };

        Assert.True(item.IsMatchingLoadItem(load));
    }

    [Fact]
    public void ToString_ReturnsExpectedFormat()
    {
        var item = new ScheduleItem { Discipline = "Math", Speciality = "CS-1" };
        Assert.Equal("Math - CS-1", item.ToString());
    }
}
