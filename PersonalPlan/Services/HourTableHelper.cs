using PersonalPlan.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using PersonalPlan.Enums;

namespace PersonalPlan.Services
{
    public static class HourTableHelper
    {
        public static (string ShortName, string FullName) GetHourName(int index) => index switch
        {
            0 => ("Лк", "Лекционные занятия"),
            1 => ("Лб", "Лабораторные занятия"),
            2 => ("Пр", "Практические занятия"),
            3 => ("Кн", "Консультации"),
            4 => ("Экз", "Экзамены"),
            5 => ("Зач", "Зачеты"),
            6 => ("КП", "Курсовое проектирование"),
            7 => ("КР", "Курсовые работы"),
            8 => ("РГР", "Расчетно-графические работы"),
            9 => ("Тст", "Тесты"),
            10 => ("УПП", "Учебно-производственные практики"),
            11 => ("ДП", "Дипломное проектирование"),
            12 => ("РДП", "Рецензирование дипломных проектов"),
            13 => ("ГЭК", "Государственные экзамены"),
            _ => ("?", "Неизвестно")
        };

        public static List<string> ValidateMonthlyDistribution(
    IEnumerable<StudyLoadItem> annualReference,
    IEnumerable<LoadPack> semesterMonths,
    DataCalculator calculator)
        {
            var errors = new List<string>();
            if (annualReference == null || calculator == null || semesterMonths == null || !semesterMonths.Any())
                return errors;

            foreach (var yearItem in annualReference)
            {
                for (int h = 0; h < StudyLoadItem.HoursCount; h++)
                {
                    var diff = calculator.GetDifference(yearItem.Discipline, yearItem.Speciality, yearItem.StudentsCount, h, yearItem[h], semesterMonths);

                    if (Math.Abs(diff) > 0.01)
                    {
                        var typeName = GetHourName(h).ShortName;
                        var roundedDiff = Math.Round(diff, 2);

                        var msg = diff > 0
                            ? $"{yearItem.Discipline} ({yearItem.Speciality}): не распределено {roundedDiff} ч. ({typeName})"
                            : $"{yearItem.Discipline} ({yearItem.Speciality}): лишние {Math.Abs(roundedDiff)} ч. ({typeName})";

                        errors.Add(msg);
                    }
                }
            }
            return errors;
        }

        public static List<string> ValidateMonthlyDistribution(PersonalPlanPack plan, DataCalculator calculator)
        {
            var errors = new List<string>();
            if (plan == null || calculator == null) return errors;

            var autumnMonths = new[] { Month.September, Month.October, Month.November, Month.December, Month.January };
            var springMonths = new[] { Month.February, Month.March, Month.April, Month.May, Month.June, Month.July };

            var autumnPacks = autumnMonths.Select(m => plan.MonthLoad[m]);
            errors.AddRange(ValidateMonthlyDistribution(plan.YearLoad.AutumnTerm.Load, autumnPacks, calculator));

            var springPacks = springMonths.Select(m => plan.MonthLoad[m]);
            errors.AddRange(ValidateMonthlyDistribution(plan.YearLoad.SpringTerm.Load, springPacks, calculator));

            return errors;
        }
    }
}