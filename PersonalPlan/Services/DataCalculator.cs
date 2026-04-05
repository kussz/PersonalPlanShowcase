using PersonalPlan.Enums;
using PersonalPlan.Extensions;
using PersonalPlan.Models;
using Radzen.Blazor.Rendering;
using System;
using System.Collections.Generic;
using System.Linq;

namespace PersonalPlan.Services
{
    public class DataCalculator
    {
        private const int IDX_LECTURES = 0;
        private const int IDX_LABS = 1;
        private const int IDX_PRACTICES = 2;
        private const int IDX_CONSULTATIONS = 3;
        private const int IDX_EXAMS = 4;

        public Dictionary<Month, LoadPack> GetMonthPlanByYearLoad(PersonalPlanPack plan)
        {
            var firstTermMonthPack = GetEmptyMonthPack(false);
            var secondTermMonthPack = GetEmptyMonthPack(true);

            DateTime autumnAnchor = new DateTime(plan.StartYear, 9, 1);
            FillMonthPlan(firstTermMonthPack, plan.YearLoad.AutumnTerm, Month.December, autumnAnchor, plan.ScheduleItems.Where(x => x.IsAutumn).ToList());

            DateTime springAnchor = new DateTime(plan.StartYear + 1, 2, 1);
            FillMonthPlan(secondTermMonthPack, plan.YearLoad.SpringTerm, Month.May, springAnchor, plan.ScheduleItems.Where(x => !x.IsAutumn).ToList());

            return firstTermMonthPack.Concat(secondTermMonthPack).ToDictionary(x => x.Key, x => x.Value);
        }

        public void FillMonthPlan(
            Dictionary<Month, LoadPack> monthPack,
            LoadPack termPack,
            Month deadlineMonth,
            DateTime semesterAnchor,
            List<ScheduleItem> schedule)
        {
            var allMonths = monthPack.Keys.ToList();
            int deadlineIdx = allMonths.IndexOf(deadlineMonth);
            Month sessionMonth = (deadlineIdx + 1 < allMonths.Count) ? allMonths[deadlineIdx + 1] : deadlineMonth;

            var distributionMonths = allMonths.Take(deadlineIdx + 1).ToList();

            foreach (var termItem in termPack.Load)
            {
                var monthItems = CreateEmptyMonthItems(termItem, allMonths);
                double[] assignedSum = new double[StudyLoadItem.HoursCount];

                for (int i = 0; i < StudyLoadItem.HoursCount; i++)
                {
                    double totalToDistribute = termItem[i];
                    if (totalToDistribute <= 0) continue;

                    if (i <= 2)    
                    {
                        var itemType = MapIndexToWorkType(i);
                        var scheduleEntries = schedule.Where(s =>
                            s.Discipline == termItem.Discipline &&
                            s.Speciality == termItem.Speciality &&
                            s.WorkType == itemType).ToList();

                        if (scheduleEntries.Any())
                        {
                            DistributeBySchedule(monthItems, scheduleEntries, i, totalToDistribute, semesterAnchor, distributionMonths, ref assignedSum[i]);
                        }
                        else
                        {
                            DistributeEqually(monthItems, i, totalToDistribute, deadlineMonth, distributionMonths, ref assignedSum[i]);
                        }
                    }
                    else if (i == IDX_CONSULTATIONS || i == IDX_EXAMS)
                    {
                        monthItems[sessionMonth][i] = totalToDistribute;
                    }
                    else
                    {
                        monthItems[deadlineMonth][i] = totalToDistribute;
                    }
                }

                foreach (var m in allMonths)
                {
                    monthPack[m].Load.Add(monthItems[m]);
                }
            }
        }

        private void DistributeBySchedule(
            Dictionary<Month, StudyLoadItem> monthItems,
            List<ScheduleItem> scheduleEntries,
            int hourIdx,
            double totalLimit,
            DateTime anchor,
            List<Month> activeMonths,
            ref double assignedTotal)
        {
            foreach (var month in activeMonths)
            {
                double monthHours = 0;
                int monthInt = month.GetMonthNumber();

                int currentYear = (monthInt < anchor.Month) ? anchor.Year + 1 : anchor.Year;

                int daysInMonth = DateTime.DaysInMonth(currentYear, monthInt);

                for (int day = 1; day <= daysInMonth; day++)
                {
                    DateTime date = new DateTime(currentYear, monthInt, day);

                    if (date < anchor) continue;

                    var daySchedule = scheduleEntries.Where(s => s.DayOfWeek == date.DayOfWeek);

                    foreach (var entry in daySchedule)
                    {
                        if (IsDateMatchingFrequency(date, entry.Frequency, anchor))
                        {
                            monthHours += entry.Hours;
                        }
                    }
                }

                if (assignedTotal + monthHours > totalLimit)
                {
                    monthItems[month][hourIdx] = Math.Max(0, totalLimit - assignedTotal);
                    assignedTotal = totalLimit;
                    continue;
                }

                monthItems[month][hourIdx] = monthHours;
                assignedTotal += monthHours;
            }
        }

        private void DistributeEqually(Dictionary<Month, StudyLoadItem> monthItems, int hourIdx, double total, Month deadlineMonth, List<Month> activeMonths, ref double assignedTotal)
        {
            int count = activeMonths.Count;
            foreach (var m in activeMonths)
            {
                if (m == deadlineMonth)
                {
                    monthItems[m][hourIdx] = Math.Max(0, total - assignedTotal);
                }
                else
                {
                    double share = Math.Floor(total / count / 2) * 2;
                    monthItems[m][hourIdx] = share;
                    assignedTotal += share;
                }
            }
        }

        private bool IsDateMatchingFrequency(DateTime date, ScheduleFrequency freq, DateTime anchor)
        {
            if (freq == ScheduleFrequency.EveryWeek) return true;

            int weekNum = (date.Date - anchor.Date).Days / 7 + 1;
            bool isOddWeek = weekNum % 2 != 0;

            return freq == ScheduleFrequency.AboveLine ? isOddWeek : !isOddWeek;
        }

        private Dictionary<Month, StudyLoadItem> CreateEmptyMonthItems(StudyLoadItem termItem, List<Month> months)
        {
            return months.ToDictionary(m => m, m => new StudyLoadItem
            {
                Discipline = termItem.Discipline,
                Faculty = termItem.Faculty,
                Speciality = termItem.Speciality,
                Course = termItem.Course,
                StudentsCount = termItem.StudentsCount
            });
        }

        private StudyWorkType MapIndexToWorkType(int index) => index switch
        {
            0 => StudyWorkType.Lecture,
            1 => StudyWorkType.Laboratory,
            _ => StudyWorkType.Practice
        };

        public Dictionary<Month, LoadPack> GetEmptyMonthPack(bool isSecondTerm)
        {
            return isSecondTerm
                ? new Dictionary<Month, LoadPack> { { Month.February, new() }, { Month.March, new() }, { Month.April, new() }, { Month.May, new() }, { Month.June, new() }, { Month.July, new() } }
                : new Dictionary<Month, LoadPack> { { Month.September, new() }, { Month.October, new() }, { Month.November, new() }, { Month.December, new() }, { Month.January, new() } };
        }
        public double GetDifference(string discipline, string speciality, int studentsCount, int hourIndex, double yearValue, IEnumerable<LoadPack> semesterMonths)
        {
            double currentSum = semesterMonths
                .SelectMany(m => m.Load)
                .Where(i => i.Discipline == discipline && i.Speciality == speciality && i.StudentsCount == studentsCount)
                .Sum(i => i[hourIndex]);

            return yearValue - currentSum;
        }
        private string GetItemKey(StudyLoadItem item) =>
    $"{item.Discipline}|{item.Speciality}|{item.StudentsCount}";

        public Dictionary<string, double[]> GetSemesterDiffMap(List<StudyLoadItem> annualLoad, IEnumerable<LoadPack> semesterMonths)
        {
            var map = new Dictionary<string, double[]>();
            if (annualLoad == null || semesterMonths == null) return map;

            foreach (var yearItem in annualLoad)
            {
                var diffs = new double[StudyLoadItem.HoursCount];
                var key = GetItemKey(yearItem);

                // Считаем сумму по всем месяцам один раз для всей строки
                var monthlyItems = semesterMonths
                    .SelectMany(m => m.Load)
                    .Where(i => i.Discipline == yearItem.Discipline &&
                                i.Speciality == yearItem.Speciality &&
                                i.StudentsCount == yearItem.StudentsCount)
                    .ToList();

                for (int h = 0; h < StudyLoadItem.HoursCount; h++)
                {
                    double monthlySum = monthlyItems.Sum(i => i[h]);
                    diffs[h] = yearItem[h] - monthlySum;
                }
                map[key] = diffs;
            }
            return map;
        }
        public Dictionary<Month, LoadPack> GetEmptyLoad()
        {
            return GetEmptyMonthPack(false)
                    .Concat(GetEmptyMonthPack(true))
                    .ToDictionary(x => x.Key, x => x.Value);
        }


        public StudyLoadItem CalculateTotalFromMonths(PersonalPlanPack plan, IEnumerable<Month> months, bool isFact)
        {
            var total = new StudyLoadItem { Discipline = "Итого" };
            var sourceDict = isFact ? plan.MonthFactLoad : plan.MonthLoad;

            foreach (var month in months)
            {
                if (sourceDict.TryGetValue(month, out var pack))
                {
                    var monthTotal = pack.TotalLoad;
                    for (int i = 0; i < StudyLoadItem.HoursCount; i++)
                        total[i] += monthTotal[i];
                }
            }
            return total;
        }
    }
}