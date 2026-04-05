using PersonalPlan.Enums;
using PersonalPlan.Models;
using PersonalPlan.Services;

namespace PersonalPlan.Tests;

public class HourTableHelperTests
{
    private readonly DataCalculator _calculator = new();

    [Fact]
    public void ValidateMonthlyDistribution_ReturnsError_WhenHoursAreNotFullyDistributed()
    {
        var annualReference = new List<StudyLoadItem>
        {
            TestDataFactory.CreateLoadItem("Физика", "ИСИТ", 30, lectures: 10)
        };

        var semesterMonths = new List<LoadPack>
        {
            new()
            {
                Load = { TestDataFactory.CreateLoadItem("Физика", "ИСИТ", 30, lectures: 6) }
            }
        };

        var errors = HourTableHelper.ValidateMonthlyDistribution(annualReference, semesterMonths, _calculator);

        Assert.Single(errors);
        Assert.Contains("не распределено 4", errors[0]);
        Assert.Contains("(Лк)", errors[0]);
    }

    [Fact]
    public void ValidateMonthlyDistribution_ReturnsNoErrors_WhenHoursAreFullyDistributed()
    {
        var annualReference = new List<StudyLoadItem>
        {
            TestDataFactory.CreateLoadItem("Алгоритмы", "ИСИТ", 18, lectures: 8, labs: 4)
        };

        var semesterMonths = new List<LoadPack>
        {
            new()
            {
                Load = { TestDataFactory.CreateLoadItem("Алгоритмы", "ИСИТ", 18, lectures: 5, labs: 1) }
            },
            new()
            {
                Load = { TestDataFactory.CreateLoadItem("Алгоритмы", "ИСИТ", 18, lectures: 3, labs: 3) }
            }
        };

        var errors = HourTableHelper.ValidateMonthlyDistribution(annualReference, semesterMonths, _calculator);

        Assert.Empty(errors);
    }

    [Theory]
    [InlineData(0,  "Лк",  "Лекционные занятия")]
    [InlineData(1,  "Лб",  "Лабораторные занятия")]
    [InlineData(2,  "Пр",  "Практические занятия")]
    [InlineData(3,  "Кн",  "Консультации")]
    [InlineData(4,  "Экз", "Экзамены")]
    [InlineData(5,  "Зач", "Зачеты")]
    [InlineData(6,  "КП",  "Курсовое проектирование")]
    [InlineData(7,  "КР",  "Курсовые работы")]
    [InlineData(8,  "РГР", "Расчетно-графические работы")]
    [InlineData(9,  "Тст", "Тесты")]
    [InlineData(10, "УПП", "Учебно-производственные практики")]
    [InlineData(11, "ДП",  "Дипломное проектирование")]
    [InlineData(12, "РДП", "Рецензирование дипломных проектов")]
    [InlineData(13, "ГЭК", "Государственные экзамены")]
    public void GetHourName_ReturnsCorrectNames_ForValidIndex(int index, string expectedShort, string expectedFull)
    {
        var (shortName, fullName) = HourTableHelper.GetHourName(index);
        Assert.Equal(expectedShort, shortName);
        Assert.Equal(expectedFull, fullName);
    }

    [Fact]
    public void GetHourName_ReturnsUnknown_ForOutOfRangeIndex()
    {
        var (shortName, fullName) = HourTableHelper.GetHourName(99);
        Assert.Equal("?", shortName);
        Assert.Equal("Неизвестно", fullName);
    }

    [Fact]
    public void ValidateMonthlyDistribution_ReturnsError_WhenHoursExceedAnnual()
    {
        var annualReference = new List<StudyLoadItem>
        {
            TestDataFactory.CreateLoadItem("Физика", "ИСИТ", 30, lectures: 4)
        };
        var semesterMonths = new List<LoadPack>
        {
            new() { Load = { TestDataFactory.CreateLoadItem("Физика", "ИСИТ", 30, lectures: 6) } }
        };

        var errors = HourTableHelper.ValidateMonthlyDistribution(annualReference, semesterMonths, _calculator);

        Assert.Single(errors);
        Assert.Contains("лишние 2", errors[0]);
        Assert.Contains("(Лк)", errors[0]);
    }

    [Fact]
    public void ValidateMonthlyDistribution_ReturnsEmpty_WhenAnnualReferenceIsNull()
    {
        var errors = HourTableHelper.ValidateMonthlyDistribution(null!, new List<LoadPack>(), _calculator);
        Assert.Empty(errors);
    }

    [Fact]
    public void ValidateMonthlyDistribution_ReturnsEmpty_WhenSemesterMonthsIsEmpty()
    {
        var annualReference = new List<StudyLoadItem>
        {
            TestDataFactory.CreateLoadItem("Химия", "ИСИТ", 20, lectures: 10)
        };
        var errors = HourTableHelper.ValidateMonthlyDistribution(annualReference, new List<LoadPack>(), _calculator);
        Assert.Empty(errors);
    }

    [Fact]
    public void ValidateMonthlyDistribution_WithPlan_ReportsUndistributedHoursForBothTerms()
    {
        var plan = new PersonalPlanPack
        {
            StartYear = 2025,
            YearLoad = new YearLoadPack
            {
                AutumnTerm = new LoadPack
                {
                    Load = { TestDataFactory.CreateLoadItem("Матан", "ИСИТ", 25, lectures: 8) }
                },
                SpringTerm = new LoadPack
                {
                    Load = { TestDataFactory.CreateLoadItem("Физика", "ИСИТ", 25, labs: 6) }
                }
            },
            MonthLoad = _calculator.GetEmptyLoad(),
            MonthFactLoad = new Dictionary<Month, LoadPack>()
        };

        var errors = HourTableHelper.ValidateMonthlyDistribution(plan, _calculator);

        Assert.Contains(errors, e => e.Contains("Матан") && e.Contains("не распределено"));
        Assert.Contains(errors, e => e.Contains("Физика") && e.Contains("не распределено"));
    }
}
