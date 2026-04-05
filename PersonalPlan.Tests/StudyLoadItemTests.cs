using PersonalPlan.Enums;
using PersonalPlan.Models;

namespace PersonalPlan.Tests;

public class StudyLoadItemTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(4)]
    [InlineData(5)]
    [InlineData(6)]
    [InlineData(7)]
    [InlineData(8)]
    [InlineData(9)]
    [InlineData(10)]
    [InlineData(11)]
    [InlineData(12)]
    [InlineData(13)]
    public void Indexer_SetAndGet_RoundTripsForAllIndices(int index)
    {
        var item = new StudyLoadItem();
        item[index] = 42.5;
        Assert.Equal(42.5, item[index]);
    }

    [Fact]
    public void Indexer_Get_ThrowsIndexOutOfRangeException_ForInvalidIndex()
    {
        var item = new StudyLoadItem();
        Assert.Throws<IndexOutOfRangeException>(() => _ = item[14]);
    }

    [Fact]
    public void Indexer_Set_ThrowsIndexOutOfRangeException_ForInvalidIndex()
    {
        var item = new StudyLoadItem();
        Assert.Throws<IndexOutOfRangeException>(() => item[14] = 1.0);
    }

    [Fact]
    public void Total_SumsAllFields()
    {
        var item = new StudyLoadItem { Lectures = 10, Labs = 5, Practices = 3, Exams = 2 };
        Assert.Equal(20, item.Total);
    }

    [Fact]
    public void Total_ReturnsZero_WhenAllFieldsAreDefault()
    {
        var item = new StudyLoadItem();
        Assert.Equal(0, item.Total);
    }

    [Fact]
    public void AddOperator_SumsCorrespondingHourFields()
    {
        var a = new StudyLoadItem { Lectures = 4, Labs = 2, Discipline = "Math", Faculty = Faculty.FAIS };
        var b = new StudyLoadItem { Lectures = 6, Labs = 3 };

        var result = a + b;

        Assert.Equal(10, result.Lectures);
        Assert.Equal(5, result.Labs);
        Assert.Equal("Math", result.Discipline);
        Assert.Equal(Faculty.FAIS, result.Faculty);
    }

    [Fact]
    public void AddOperator_PreservesAllHoursCount()
    {
        var a = new StudyLoadItem { Lectures = 1, Exams = 2, Diploms = 3 };
        var b = new StudyLoadItem { Lectures = 1, Exams = 2, Diploms = 3 };

        var result = a + b;

        Assert.Equal(2, result.Lectures);
        Assert.Equal(4, result.Exams);
        Assert.Equal(6, result.Diploms);
    }

    [Fact]
    public void Enumeration_YieldsExactlyHoursCountValues()
    {
        var item = new StudyLoadItem { Lectures = 1, Labs = 2, Practices = 3 };

        var values = item.ToList();

        Assert.Equal(StudyLoadItem.HoursCount, values.Count);
        Assert.Equal(1, values[0]); // Lectures
        Assert.Equal(2, values[1]); // Labs
        Assert.Equal(3, values[2]); // Practices
    }

    [Fact]
    public void GroupsCount_ReturnsSingleGroup_WhenSpecialityHasNoComma()
    {
        var item = new StudyLoadItem { Speciality = "ИСИТ-11" };
        Assert.Equal(1, item.GroupsCount);
    }

    [Fact]
    public void GroupsCount_ReturnsCorrectCount_WhenMultipleGroupsAreListed()
    {
        var item = new StudyLoadItem { Speciality = "ИСИТ-11, ИСИТ-12, МТ-11" };
        Assert.Equal(3, item.GroupsCount);
    }

    [Fact]
    public void HoursCount_IsEqualToFourteen()
    {
        Assert.Equal(14, StudyLoadItem.HoursCount);
    }
}
