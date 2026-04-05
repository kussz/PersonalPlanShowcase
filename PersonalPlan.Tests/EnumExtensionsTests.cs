using PersonalPlan.Enums;
using PersonalPlan.Extensions;

namespace PersonalPlan.Tests;

public class EnumExtensionsTests
{
    [Fact]
    public void MonthExtensions_ReturnExpectedValues()
    {
        Assert.Equal(9, Month.September.GetMonthNumber());
        Assert.Equal(1, Month.January.GetTermState());
        Assert.Equal(3, Month.July.GetTermState());
    }

    [Fact]
    public void MonthExtensions_ReturnBelarusianTitleAndTerm()
    {
        Assert.Equal("Сакавiк", Month.March.GetBelName());
        Assert.Contains("семестр", Month.March.GetTermString());
    }

    [Fact]
    public void FacultyExtensions_ReturnValuesFromAttributes()
    {
        Assert.Equal("ФАИС", Faculty.FAIS.GetAbbr());
        Assert.Equal("автоматизированных и информационных систем", Faculty.FAIS.GetName());
        Assert.Equal("энергетического", Faculty.EF.GetGenitive());
    }

    [Theory]
    [InlineData(Month.September, 9)]
    [InlineData(Month.October,   10)]
    [InlineData(Month.November,  11)]
    [InlineData(Month.December,  12)]
    [InlineData(Month.January,   1)]
    [InlineData(Month.February,  2)]
    [InlineData(Month.March,     3)]
    [InlineData(Month.April,     4)]
    [InlineData(Month.May,       5)]
    [InlineData(Month.June,      6)]
    [InlineData(Month.July,      7)]
    public void GetMonthNumber_ReturnsCorrectNumber_ForAllMonths(Month month, int expected)
    {
        Assert.Equal(expected, month.GetMonthNumber());
    }

    [Theory]
    [InlineData(Month.September, true)]
    [InlineData(Month.October,   true)]
    [InlineData(Month.November,  true)]
    [InlineData(Month.December,  true)]
    [InlineData(Month.January,   true)]  // сессионный месяц первого семестра
    [InlineData(Month.February,  false)]
    [InlineData(Month.March,     false)]
    [InlineData(Month.April,     false)]
    [InlineData(Month.May,       false)]
    [InlineData(Month.June,      false)]
    [InlineData(Month.July,      false)]
    public void IsAutumn_ReturnsExpectedValue_ForAllMonths(Month month, bool expected)
    {
        Assert.Equal(expected, month.IsAutumn());
    }

    [Fact]
    public void GetPageTitle_ContainsFirstSemesterLabel_ForAutumnMonth()
    {
        Assert.Contains("I СЕМЕСТР", Month.September.GetPageTitle());
    }

    [Fact]
    public void GetPageTitle_ContainsSecondSemesterLabel_ForSpringMonth()
    {
        Assert.Contains("II СЕМЕСТР", Month.March.GetPageTitle());
    }

    [Fact]
    public void GetTermString_ReturnsAutumnSemesterName_ForDecember()
    {
        Assert.Contains("Восеньскi", Month.December.GetTermString());
    }

    [Fact]
    public void GetTermString_ReturnsSpringSemesterName_ForApril()
    {
        Assert.Contains("Веснавы", Month.April.GetTermString());
    }
}
