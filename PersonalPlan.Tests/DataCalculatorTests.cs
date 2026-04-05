using PersonalPlan.Enums;
using PersonalPlan.Models;
using PersonalPlan.Services;

namespace PersonalPlan.Tests;

public class DataCalculatorTests
{
    private readonly DataCalculator _calculator = new();

    [Fact]
    public void GetEmptyMonthPack_FirstTerm_ReturnsExpectedMonths()
    {
        var pack = _calculator.GetEmptyMonthPack(isSecondTerm: false);

        var expectedMonths = new[]
        {
            Month.September,
            Month.October,
            Month.November,
            Month.December,
            Month.January
        };

        Assert.Equal(expectedMonths, pack.Keys);
    }

    [Fact]
    public void GetDifference_ReturnsRemainingHours()
    {
        var semesterMonths = new List<LoadPack>
        {
            new()
            {
                Load = { TestDataFactory.CreateLoadItem("Программирование", "ИСИТ", 20, lectures: 6) }
            },
            new()
            {
                Load = { TestDataFactory.CreateLoadItem("Программирование", "ИСИТ", 20, lectures: 2) }
            }
        };

        var diff = _calculator.GetDifference(
            discipline: "Программирование",
            speciality: "ИСИТ",
            studentsCount: 20,
            hourIndex: 0,
            yearValue: 12,
            semesterMonths: semesterMonths);

        Assert.Equal(4, diff);
    }

    [Fact]
    public void GetSemesterDiffMap_ReturnsDiffByEachHour()
    {
        var annualLoad = new List<StudyLoadItem>
        {
            TestDataFactory.CreateLoadItem("БД", "ИСИТ", 25, lectures: 20, labs: 10)
        };

        var semesterMonths = new List<LoadPack>
        {
            new()
            {
                Load = { TestDataFactory.CreateLoadItem("БД", "ИСИТ", 25, lectures: 6, labs: 2) }
            },
            new()
            {
                Load = { TestDataFactory.CreateLoadItem("БД", "ИСИТ", 25, lectures: 8, labs: 5) }
            }
        };

        var result = _calculator.GetSemesterDiffMap(annualLoad, semesterMonths);
        var key = "БД|ИСИТ|25";

        Assert.True(result.ContainsKey(key));
        Assert.Equal(6, result[key][0]); // lectures: 20 - (6 + 8)
        Assert.Equal(3, result[key][1]); // labs: 10 - (2 + 5)
    }

    [Fact]
    public void GetEmptyMonthPack_SecondTerm_ReturnsExpectedMonths()
    {
        var pack = _calculator.GetEmptyMonthPack(isSecondTerm: true);

        var expectedMonths = new[]
        {
            Month.February,
            Month.March,
            Month.April,
            Month.May,
            Month.June,
            Month.July
        };

        Assert.Equal(expectedMonths, pack.Keys);
    }

    [Fact]
    public void GetMonthPlanByYearLoad_CapsScheduleHoursToTotal()
    {
        var plan = new PersonalPlanPack
        {
            StartYear = 2025,
            YearLoad = new YearLoadPack
            {
                AutumnTerm = new LoadPack
                {
                    Load =
                    {
                        new StudyLoadItem
                        {
                            Discipline = "Math",
                            Speciality = "CS-1",
                            StudentsCount = 20,
                            Lectures = 4
                        }
                    }
                },
                SpringTerm = new LoadPack()
            },
            ScheduleItems = new List<ScheduleItem>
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
            }
        };

        var result = _calculator.GetMonthPlanByYearLoad(plan);

        var september = result[Month.September].Load.Single(i => i.Discipline == "Math");
        var october = result[Month.October].Load.Single(i => i.Discipline == "Math");
        var december = result[Month.December].Load.Single(i => i.Discipline == "Math");

        Assert.Equal(4, september.Lectures);
        Assert.Equal(0, october.Lectures);
        Assert.Equal(0, december.Lectures);
    }

    [Fact]
    public void GetMonthPlanByYearLoad_PlacesConsultationsExamsAndOtherHours()
    {
        var plan = new PersonalPlanPack
        {
            StartYear = 2025,
            YearLoad = new YearLoadPack
            {
                AutumnTerm = new LoadPack
                {
                    Load =
                    {
                        new StudyLoadItem
                        {
                            Discipline = "Physics",
                            Speciality = "CS-2",
                            StudentsCount = 18,
                            Consultations = 3,
                            Exams = 2,
                            Tests = 5
                        }
                    }
                },
                SpringTerm = new LoadPack()
            }
        };

        var result = _calculator.GetMonthPlanByYearLoad(plan);

        var january = result[Month.January].Load.Single(i => i.Discipline == "Physics");
        var december = result[Month.December].Load.Single(i => i.Discipline == "Physics");

        Assert.Equal(3, january.Consultations);
        Assert.Equal(2, january.Exams);
        Assert.Equal(5, december.Tests);
    }

    [Fact]
    public void GetEmptyLoad_ReturnsAllElevenMonths()
    {
        var load = _calculator.GetEmptyLoad();

        Assert.Equal(11, load.Count);
        Assert.True(load.ContainsKey(Month.September)); // first autumn month
        Assert.True(load.ContainsKey(Month.July));      // last spring month
    }

    [Fact]
    public void GetMonthPlanByYearLoad_DistributesAutumnTermEquallyWhenNoSchedule()
    {
        // distributionMonths = [Sep, Oct, Nov, Dec], count = 4
        // share = Math.Floor(10 / 4 / 2) * 2 = Math.Floor(1.25) * 2 = 2
        // Sep: 2, Oct: 2, Nov: 2, Dec (deadline): 10 - 6 = 4, Jan: 0
        var plan = new PersonalPlanPack
        {
            StartYear = 2025,
            YearLoad = new YearLoadPack
            {
                AutumnTerm = new LoadPack
                {
                    Load = { new StudyLoadItem { Discipline = "Math", Speciality = "CS-1", StudentsCount = 20, Lectures = 10 } }
                },
                SpringTerm = new LoadPack()
            },
            ScheduleItems = new List<ScheduleItem>()
        };

        var result = _calculator.GetMonthPlanByYearLoad(plan);

        var sep = result[Month.September].Load.Single(i => i.Discipline == "Math");
        var oct = result[Month.October].Load.Single(i => i.Discipline == "Math");
        var dec = result[Month.December].Load.Single(i => i.Discipline == "Math");
        var jan = result[Month.January].Load.Single(i => i.Discipline == "Math");

        Assert.Equal(2, sep.Lectures);
        Assert.Equal(2, oct.Lectures);
        Assert.Equal(4, dec.Lectures);
        Assert.Equal(0, jan.Lectures);
    }

    [Fact]
    public void GetMonthPlanByYearLoad_SpringTerm_DistributesLoadCorrectly()
    {
        // Spring distributionMonths = [Feb, Mar, Apr, May], count = 4
        // share = Math.Floor(4 / 4 / 2) * 2 = Math.Floor(0.5) * 2 = 0
        // Feb: 0, Mar: 0, Apr: 0, May (deadline): 4 - 0 = 4
        // Exams → sessionMonth = June
        var plan = new PersonalPlanPack
        {
            StartYear = 2025,
            YearLoad = new YearLoadPack
            {
                AutumnTerm = new LoadPack(),
                SpringTerm = new LoadPack
                {
                    Load = { new StudyLoadItem { Discipline = "Phys", Speciality = "CS-1", StudentsCount = 20, Lectures = 4, Exams = 3 } }
                }
            },
            ScheduleItems = new List<ScheduleItem>()
        };

        var result = _calculator.GetMonthPlanByYearLoad(plan);

        var may = result[Month.May].Load.Single(i => i.Discipline == "Phys");
        var june = result[Month.June].Load.Single(i => i.Discipline == "Phys");

        Assert.Equal(4, may.Lectures);
        Assert.Equal(3, june.Exams);
    }

    [Fact]
    public void GetMonthPlanByYearLoad_AboveLineFrequency_DistributesOnlyOddWeeks()
    {
        // anchor = 2025-09-01 (Monday)
        // AboveLine Mondays in Sep: Sep 1 (week 1, odd), Sep 15 (week 3), Sep 29 (week 5) → 3 × 2 = 6h
        // total = 6 → September absorbs all, October gets 0
        var plan = new PersonalPlanPack
        {
            StartYear = 2025,
            YearLoad = new YearLoadPack
            {
                AutumnTerm = TestDataFactory.CreateLoadPack(
                    new StudyLoadItem { Discipline = "Chem", Speciality = "CS-1", StudentsCount = 20, Lectures = 6 }),
                SpringTerm = new LoadPack()
            },
            ScheduleItems = new List<ScheduleItem>
            {
                TestDataFactory.CreateScheduleItem("Chem", frequency: ScheduleFrequency.AboveLine)
            }
        };

        var result = _calculator.GetMonthPlanByYearLoad(plan);

        var sep = result[Month.September].Load.Single(i => i.Discipline == "Chem");
        var oct = result[Month.October].Load.Single(i => i.Discipline == "Chem");

        Assert.Equal(6, sep.Lectures);
        Assert.Equal(0, oct.Lectures);
    }

    [Fact]
    public void GetMonthPlanByYearLoad_BelowLineFrequency_DistributesOnlyEvenWeeks()
    {
        // anchor = 2025-09-01 (Monday)
        // BelowLine Mondays in Sep: Sep 8 (week 2, even), Sep 22 (week 4) → 2 × 2 = 4h
        // total = 4 → September absorbs all, October gets 0
        var plan = new PersonalPlanPack
        {
            StartYear = 2025,
            YearLoad = new YearLoadPack
            {
                AutumnTerm = TestDataFactory.CreateLoadPack(
                    new StudyLoadItem { Discipline = "Bio", Speciality = "CS-1", StudentsCount = 20, Lectures = 4 }),
                SpringTerm = new LoadPack()
            },
            ScheduleItems = new List<ScheduleItem>
            {
                TestDataFactory.CreateScheduleItem("Bio", frequency: ScheduleFrequency.BelowLine)
            }
        };

        var result = _calculator.GetMonthPlanByYearLoad(plan);

        var sep = result[Month.September].Load.Single(i => i.Discipline == "Bio");
        var oct = result[Month.October].Load.Single(i => i.Discipline == "Bio");

        Assert.Equal(4, sep.Lectures);
        Assert.Equal(0, oct.Lectures);
    }

    [Fact]
    public void CalculateTotalFromMonths_SumsHoursAcrossSpecifiedMonths()
    {
        var plan = new PersonalPlanPack
        {
            StartYear = 2025,
            YearLoad = new YearLoadPack(),
            MonthLoad = _calculator.GetEmptyLoad(),
            MonthFactLoad = new Dictionary<Month, LoadPack>()
        };
        plan.MonthLoad[Month.September].Load.Add(
            TestDataFactory.CreateLoadItem("Math", "CS", 20, lectures: 4, labs: 2));
        plan.MonthLoad[Month.October].Load.Add(
            TestDataFactory.CreateLoadItem("Math", "CS", 20, lectures: 6, labs: 4));

        var total = _calculator.CalculateTotalFromMonths(plan, new[] { Month.September, Month.October }, isFact: false);

        Assert.Equal(10, total.Lectures);
        Assert.Equal(6, total.Labs);
    }

    [Fact]
    public void CalculateTotalFromMonths_ReturnsZero_WhenMonthsAreEmpty()
    {
        var plan = new PersonalPlanPack
        {
            StartYear = 2025,
            YearLoad = new YearLoadPack(),
            MonthLoad = _calculator.GetEmptyLoad(),
            MonthFactLoad = new Dictionary<Month, LoadPack>()
        };

        var total = _calculator.CalculateTotalFromMonths(plan, new[] { Month.September, Month.October }, isFact: false);

        Assert.Equal(0, total.Lectures);
        Assert.Equal(0, total.Labs);
    }

    [Fact]
    public void CalculateTotalFromMonths_UsesFact_WhenIsFact()
    {
        var plan = new PersonalPlanPack
        {
            StartYear = 2025,
            YearLoad = new YearLoadPack(),
            MonthLoad = _calculator.GetEmptyLoad(),
            MonthFactLoad = _calculator.GetEmptyLoad()
        };
        plan.MonthFactLoad[Month.September].Load.Add(
            TestDataFactory.CreateLoadItem("Math", "CS", 20, lectures: 8));
        plan.MonthLoad[Month.September].Load.Add(
            TestDataFactory.CreateLoadItem("Math", "CS", 20, lectures: 2));

        var factTotal = _calculator.CalculateTotalFromMonths(plan, new[] { Month.September }, isFact: true);
        var planTotal = _calculator.CalculateTotalFromMonths(plan, new[] { Month.September }, isFact: false);

        Assert.Equal(8, factTotal.Lectures);
        Assert.Equal(2, planTotal.Lectures);
    }

    [Fact]
    public void GetSemesterDiffMap_ReturnsEmpty_WhenAnnualLoadIsNull()
    {
        var result = _calculator.GetSemesterDiffMap(null!, new List<LoadPack>());
        Assert.Empty(result);
    }

    [Fact]
    public void GetSemesterDiffMap_ReturnsEmpty_WhenSemesterMonthsIsNull()
    {
        var result = _calculator.GetSemesterDiffMap(new List<StudyLoadItem>(), null!);
        Assert.Empty(result);
    }
}
