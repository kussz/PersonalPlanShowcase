using ClosedXML.Excel;
using DocumentFormat.OpenXml.Office2016.Excel;
using DocumentFormat.OpenXml.Spreadsheet;
using DocumentFormat.OpenXml.Wordprocessing;
using PersonalPlan.Enums;
using PersonalPlan.Extensions;
using PersonalPlan.Models;
using SQLitePCL;
using System.Numerics;
using System.Runtime.CompilerServices;      

namespace PersonalPlan.Services
{
    public class ExcelExporter
    {
        private readonly IWebHostEnvironment _env;
        private DataCalculator _calculator;

        public ExcelExporter(IWebHostEnvironment env)
        {
            _env = env;
            _calculator = new DataCalculator();
        }

        public async Task<Stream> FillStudyPlanAsync(PersonalPlanPack plan)
        {
            var templatePath = Path.Combine(_env.ContentRootPath, "Templates", "PlanTemplate.xlsx");
            if (!File.Exists(templatePath))
                throw new FileNotFoundException("Файл шаблона не найден", templatePath);

            using var workbook = new XLWorkbook(templatePath);

            FillTitle(workbook.Worksheet(1), plan);
            FillGeneralWorkPlan(workbook.Worksheet(2), plan);

            FillPeriodWork(workbook.Worksheet(3), plan.MetodicalWorks);
            FillPeriodWork(workbook.Worksheet(4), plan.ScienceWorks);
            FillWork(workbook.Worksheet(5), plan.LeadershipWork, 0);
            FillWork(workbook.Worksheet(5), plan.IdeologyWork, 1);

            var monthTemplate = workbook.Worksheet("monthTemplate");
            var monthTemplate_TermEnd = workbook.Worksheet("monthTemplate_TermEnd");
            var monthTemplate_YearEnd = workbook.Worksheet("monthTemplate_YearEnd");
            foreach (var load in plan.MonthFactLoad)
            {
                IXLWorksheet template = monthTemplate;
                switch (load.Key.GetTermState())
                {
                    case 1:
                        template = monthTemplate_TermEnd;
                        break;
                    case 3:
                        template = monthTemplate_YearEnd;
                        break;
                
                }
                FillMonthSheet(template, load, plan);
            }

            monthTemplate.Delete();
            monthTemplate_TermEnd.Delete();
            monthTemplate_YearEnd.Delete();
            var ms = new MemoryStream();
            workbook.SaveAs(ms);
            ms.Position = 0;
            return ms;
        }

        private void FillPeriodWork(IXLWorksheet ws, List<PeriodWork> works)
        {
            var startCell = GetStartDataCell(ws, 0);
            int startRow = startCell.Address.RowNumber;
            int startCol = startCell.Address.ColumnNumber;
            int currentRowIndex = 0;
            var endRowIndex = GetEndRowIndex(ws, 0);

            foreach (var work in works)
            {
                int row = startRow + currentRowIndex;
                TryInsertRow(ws, row, ref endRowIndex);

                ws.Cell(row, startCol).Value = currentRowIndex + 1;
                ws.Cell(row, startCol+1).Value = work.Title;
                ws.Cell(row, startCol+7).Value = work.StartDate.ToString();
                ws.Cell(row, startCol+8).Value = work.EndDate.ToString();
                currentRowIndex++;
            }
            ws.Columns(2,10).AdjustToContents();
        }
        private void FillWork(IXLWorksheet ws, List<string> works, int startCellIndex)
        {
            var startCell = GetStartDataCell(ws, startCellIndex);
            int startRow = startCell.Address.RowNumber;
            int startCol = startCell.Address.ColumnNumber;
            int currentRowIndex = 0;
            var endRowIndex = GetEndRowIndex(ws, startCellIndex);

            foreach (var work in works)
            {
                int row = startRow + currentRowIndex;
                TryInsertRow(ws, row, ref endRowIndex);

                ws.Cell(row, startCol).Value = currentRowIndex + 1;
                ws.Cell(row, startCol + 1).Value = work;
                currentRowIndex++;
            }
            ws.Columns(2, 2).AdjustToContents();
        }
        private void FillMonthSheet(IXLWorksheet template, KeyValuePair<Month, LoadPack> load, PersonalPlanPack plan)
        {
            var month = load.Key;
            var factPack = load.Value;
            var planPack = plan.MonthLoad.TryGetValue(month, out var p) ? p : null;

            var monthSheet = template.CopyTo(month.GetBelName());

            var replacements = new Dictionary<string, string>
            {
                { "TeacherName",     plan.Teacher.ShortFIO },
                { "Title",           month.GetPageTitle() },
                { "MonthName",       month.GetBelName()   },
                { "TermName",        month.GetTermString()   },
                { "DepartmentHead",  plan.Teacher.DepartmentHead },
            };
            FillReplacements(monthSheet, replacements);

            FillBlock(FillMonthHours, monthSheet, 0, factPack, planPack, -1);


            var endCell = GetStartDataCell(monthSheet, 1);

            if (endCell != null)
            {
                int r = endCell.Address.RowNumber;
                int c = 10;   

                var monthPlanTotal = planPack?.TotalLoad ?? new StudyLoadItem();
                FillMonthHours(monthSheet, monthSheet.Cell(r, c), monthPlanTotal, monthPlanTotal.Total);

                var monthFactTotal = factPack.TotalLoad;
                FillMonthHours(monthSheet, monthSheet.Cell(r + 1, c), monthFactTotal, monthPlanTotal.Total);
            }

            int termState = month.GetTermState();
            bool isAutumn = month.IsAutumn(); 

            if (termState == 1 || termState == 3)
            {
                var semesterMonths = isAutumn
                    ? new[] { Month.September, Month.October, Month.November, Month.December, Month.January }
                    : new[] { Month.February, Month.March, Month.April, Month.May, Month.June, Month.July };

                var semPlan = isAutumn ? plan.YearLoad.AutumnTerm.TotalLoad : plan.YearLoad.SpringTerm.TotalLoad;
                var semFact = _calculator.CalculateTotalFromMonths(plan, semesterMonths, true);

                var semStartCell = GetStartDataCell(monthSheet, 2);
                if (semStartCell != null)
                {
                    FillMonthHours(monthSheet, semStartCell, semPlan, semPlan.Total); 
                    FillMonthHours(monthSheet, monthSheet.Cell(semStartCell.Address.RowNumber + 1, semStartCell.Address.ColumnNumber), semFact, semPlan.Total); 
                }
            }

            if (termState == 3)
            {
                var allMonths = Enum.GetValues<Month>();
                var yearPlan = plan.YearLoad.AutumnTerm.TotalLoad + plan.YearLoad.SpringTerm.TotalLoad;
                var yearFact = _calculator.CalculateTotalFromMonths(plan, allMonths, true);

                var yearStartCell = GetStartDataCell(monthSheet, 3);
                if (yearStartCell != null)
                {
                    int r = yearStartCell.Address.RowNumber;
                    int c = yearStartCell.Address.ColumnNumber;
                    FillMonthHours(monthSheet, monthSheet.Cell(r, c), yearPlan, yearPlan.Total);     
                    FillMonthHours(monthSheet, monthSheet.Cell(r + 1, c), yearFact, yearFact.Total); 
                }
            }

            monthSheet.Columns(9, 25).AdjustToContents();
        }
        private void FillTitle(IXLWorksheet worksheet, PersonalPlanPack plan)
        {

            var replacements = new Dictionary<string, string>
            {
                { "TeacherName",     plan.Teacher.FullName },
                { "EducationYear",   $"{plan.StartYear}-{plan.StartYear+1}" },
                { "Faculty",         plan.Teacher.Faculty.GetGenitive() },
                { "Department",      plan.Teacher.Department },
                { "TeacherPosition", plan.Teacher.Position ?? "" },
                { "AcademicTitle",   plan.Teacher.AcademicTitle ?? "" },
                { "AcademicDegree",  plan.Teacher.AcademicDegree ?? "" },
                { "DepartmentHead",  plan.Teacher.DepartmentHead }
            };
            FillReplacements(worksheet, replacements);

        }
        private static IXLCell? GetStartDataCell(IXLWorksheet worksheet, int index = 0)
        {
            var startCell = worksheet.CellsUsed(c => c.GetString() == $"__DATA_START{index}__").FirstOrDefault();
            if (startCell?.GetString() == $"__DATA_START{index}__") startCell.Value = "";
            return startCell;
        }
        private static int? GetEndRowIndex(IXLWorksheet worksheet, int index = 0)
        {
            var endCell = worksheet.CellsUsed(c => c.GetString() == $"__DATA_END{index}__").FirstOrDefault();
            if (endCell?.GetString() == $"__DATA_END{index}__") endCell.Value = "";
            return endCell?.Address.RowNumber;
        }
        private void FillGeneralWorkPlan(IXLWorksheet ws, PersonalPlanPack plan)
        {
            FillBlock(FillYearHours, ws, 0, plan.YearLoad.AutumnTerm);
            FillYearHours(ws, GetStartDataCell(ws, 2)!, plan.YearLoad.AutumnTerm.TotalLoad,0);
            FillBlock(FillYearHours, ws, 1, plan.YearLoad.SpringTerm);
            FillYearHours(ws, GetStartDataCell(ws, 3)!, plan.YearLoad.SpringTerm.TotalLoad, 0);
            FillYearHours(ws, GetStartDataCell(ws, 4)!, plan.YearLoad.SpringTerm.TotalLoad + plan.YearLoad.AutumnTerm.TotalLoad, 0);

            var replacements = new Dictionary<string, string>
            {
                { "DepartmentHead",  plan.Teacher.DepartmentHead }
            };
            FillReplacements(ws,replacements);

            ws.Columns(5,6).AdjustToContents();
            ws.Columns(9,25).AdjustToContents();
        }
        private void FillBlock(Action<IXLWorksheet, IXLCell, StudyLoadItem, double> action,
                       IXLWorksheet ws, int startCellId, LoadPack factPack,
                       LoadPack? planPack = null, int mergeRowOffset = 0)
        {
            var cell = GetStartDataCell(ws, startCellId);
            var endRowIndex = GetEndRowIndex(ws, startCellId);

            if (cell == null) return;
            int currentRowIndex = 0;
            int startRow = cell.Address.RowNumber;
            int startCol = cell.Address.ColumnNumber;

            foreach (var item in factPack.Load)
            {
                if (item.Total <= 0) continue;
                int row = startRow + currentRowIndex;
                TryInsertRow(ws, row, ref endRowIndex);

                ws.Cell(row, startCol).Value = currentRowIndex + 1;

                ws.Column(startCol + 1).Width = 40;
                var disciplineCell = ws.Cell(row, startCol + 1);
                disciplineCell.Value = item.Discipline;
                disciplineCell.Style.Alignment.SetWrapText(true);
                disciplineCell.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

                SetRowHeightManually(ws.Row(row), item.Discipline);

                ws.Cell(row, startCol + 2).Value = item.Faculty.GetAbbr();
                ws.Cell(row, startCol + 3).Value = item.Speciality;
                ws.Cell(row, startCol + 4).Value = item.Course;
                ws.Cell(row, startCol + 5).Value = item.GroupsCount;
                ws.Cell(row, startCol + 6).Value = item.StudentsCount;
                ClearZeros(ws, row, startCol, 7);

                double plannedTotal = 0;
                if (planPack != null)
                {
                    plannedTotal = planPack.Load
                        .FirstOrDefault(p => p.Discipline == item.Discipline && p.Speciality == item.Speciality)
                        ?.Total ?? 0;
                }

                action(ws, ws.Cell(row, startCol + 7), item, plannedTotal);
                currentRowIndex++;
            }
            MergeColumns(ws, startRow + mergeRowOffset, endRowIndex, [1, 2]);
        }
        private void SetRowHeightManually(IXLRow row, string text)
        {
            if (string.IsNullOrEmpty(text)) return;

            double charactersPerLine = 30;

            var manualLines = text.Split('\n');
            int totalLines = 0;

            foreach (var line in manualLines)
            {
                totalLines += (int)Math.Ceiling(line.Length / charactersPerLine);
                if (line.Length == 0) totalLines++;      
            }

            double baseHeight = 15.5;

            double newHeight = totalLines * baseHeight;

            if (newHeight > row.Height)
            {
                row.Height = newHeight;
            }
        }
        private void ClearZeros(IXLWorksheet ws, int row, int col, int cellsNumber)
        {
            for (int i = 0; i < cellsNumber; i++)
            {
                var cell = ws.Cell(row, col + i);

                if (cell.Value.IsNumber && cell.Value.GetNumber() == 0 && !cell.HasFormula)
                {
                    cell.Value = Blank.Value;

                }
            }
        }
        private void FillYearHours(IXLWorksheet ws, IXLCell startCell, StudyLoadItem item, double planned)
        {
            var r = startCell.Address.RowNumber;
            var c = startCell.Address.ColumnNumber;

            ws.Cell(r, c).Value = item.Lectures;
            ws.Cell(r, c + 1).Value = item.Labs;
            ws.Cell(r, c + 2).Value = item.Practices;
            ws.Cell(r, c + 3).Value = item.Consultations;
            ws.Cell(r, c + 4).Value = item.Exams;
            ws.Cell(r, c + 5).Value = item.Grades;
            ws.Cell(r, c + 6).Value = item.CourseWork;
            ws.Cell(r, c + 7).Value = item.CourseProject;
            ws.Cell(r, c + 8).Value = item.RGR;
            ws.Cell(r, c + 9).Value = item.Tests;
            ws.Cell(r, c + 10).Value = item.ManufacturingPractice;
            ws.Cell(r, c + 11).Value = item.Diploms;
            ws.Cell(r, c + 12).Value = item.Reviewing;
            ws.Cell(r, c + 13).Value = item.DEK;
            ClearZeros(ws, r, c, 14);

        }
        private void FillMonthHours(IXLWorksheet ws, IXLCell startCell, StudyLoadItem item, double plannedTotal)
        {
            var r = startCell.Address.RowNumber;
            var c = startCell.Address.ColumnNumber;

            ws.Cell(r, c).Value = item.Lectures;
            ws.Cell(r, c + 1).Value = item.Labs;
            ws.Cell(r, c + 2).Value = item.Practices;
            ws.Cell(r, c + 3).Value = item.Consultations;
            ws.Cell(r, c + 4).Value = item.Exams;
            ws.Cell(r, c + 5).Value = item.Grades;
            ws.Cell(r, c + 6).Value = item.CourseProject + item.CourseWork;
            ws.Cell(r, c + 7).Value = item.RGR;
            ws.Cell(r, c + 8).Value = item.Tests;
            ws.Cell(r, c + 9).Value = item.ManufacturingPractice;
            ws.Cell(r, c + 10).Value = item.Diploms;
            ws.Cell(r, c + 11).Value = item.Reviewing;
            ws.Cell(r, c + 12).Value = item.DEK;

            ws.Cell(r, c + 14).Value = plannedTotal;

            ws.Cell(r, c + 15).Value = item.Total;

            ClearZeros(ws, r, c, 13);
        }

        private void TryInsertRow(IXLWorksheet sheet, int row, ref int? finalRow)
        {
            if (finalRow == null)
                return;
            if (row >= finalRow)
            {
                var insertedRow = sheet.Row(row).InsertRowsBelow(1).First();
                int[] mergedColumns = [1, 2];
                sheet.Row(row).CopyTo(insertedRow);

                insertedRow.Clear(XLClearOptions.Contents);
                finalRow++;
            }
        }
        private void MergeColumns(IXLWorksheet ws, int startRow, int? endRow, int[] columns)
        {
            if (endRow == null)
                return;
            foreach (var col in columns)
            {
                var rangeA = ws.Range(startRow, col, endRow.Value, col);
                rangeA.Merge();
            }
        }
        private void FillReplacements(IXLWorksheet worksheet, Dictionary<string, string> replacements)
        {
            foreach (var cell in worksheet.CellsUsed())
            {

                var text = cell.GetString();

                if (!text.Contains("{{")) continue;

                bool wasChanged = false;
                foreach (var item in replacements)
                {
                    string placeholder = $"{{{{ {item.Key} }}}}";

                    if (text.Contains(placeholder))
                    {
                        text = text.Replace(placeholder, item.Value);
                        wasChanged = true;
                    }
                }

                if (wasChanged)
                {
                    cell.Value = text;
                }
            }
        }
    }
}