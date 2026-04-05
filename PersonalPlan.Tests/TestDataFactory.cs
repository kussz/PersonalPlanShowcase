using PersonalPlan.Enums;
using PersonalPlan.Models;
using PersonalPlan.Services;

namespace PersonalPlan.Tests;

internal static class TestDataFactory
{
    public static StudyLoadItem CreateLoadItem(
        string discipline,
        string speciality,
        int studentsCount,
        double lectures = 0,
        double labs = 0,
        double practices = 0,
        double consultations = 0,
        double exams = 0)
    {
        return new StudyLoadItem
        {
            Discipline = discipline,
            Speciality = speciality,
            StudentsCount = studentsCount,
            Faculty = Faculty.FAIS,
            Lectures = lectures,
            Labs = labs,
            Practices = practices,
            Consultations = consultations,
            Exams = exams
        };
    }

    public static LoadPack CreateLoadPack(params StudyLoadItem[] items)
    {
        var pack = new LoadPack();
        pack.Load.AddRange(items);
        return pack;
    }

    public static ScheduleItem CreateScheduleItem(
        string discipline,
        string speciality = "CS-1",
        StudyWorkType workType = StudyWorkType.Lecture,
        DayOfWeek dayOfWeek = DayOfWeek.Monday,
        ScheduleFrequency frequency = ScheduleFrequency.EveryWeek,
        double hours = 2,
        bool isAutumn = true) => new ScheduleItem
        {
            Discipline = discipline,
            Speciality = speciality,
            WorkType = workType,
            DayOfWeek = dayOfWeek,
            Frequency = frequency,
            Hours = hours,
            IsAutumn = isAutumn
        };

    public static PersonalPlanPack CreatePlan()
    {
        var calculator = new DataCalculator();

        return new PersonalPlanPack
        {
            UserId = "test-user",
            TeacherInfoId = 1,
            StartYear = 2025,
            Teacher = new TeacherInfo
            {
                FullName = "Иванов Иван Иванович",
                Faculty = Faculty.FAIS
            },
            YearLoad = new YearLoadPack
            {
                AutumnTerm = new LoadPack
                {
                    Load =
                    {
                        CreateLoadItem("Математика", "ИСИТ", 25, lectures: 10, labs: 6, practices: 4, consultations: 2, exams: 2)
                    }
                },
                SpringTerm = new LoadPack()
            },
            MonthLoad = calculator.GetEmptyLoad(),
            MonthFactLoad = calculator.GetEmptyLoad(),
            MetodicalWorks = new List<PeriodWork>
            {
                new()
                {
                    Title = "Методическая работа",
                    StartDate = new DateOnly(2025, 9, 1),
                    EndDate = new DateOnly(2025, 12, 31)
                }
            },
            ScienceWorks = new List<PeriodWork>
            {
                new()
                {
                    Title = "Научная работа",
                    StartDate = new DateOnly(2025, 9, 1),
                    EndDate = new DateOnly(2026, 1, 31)
                }
            },
            LeadershipWork = new List<string> { "Кураторство группы" },
            IdeologyWork = new List<string> { "Профилактическая беседа" }
        };
    }
}
