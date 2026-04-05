using ClosedXML.Excel;
using PersonalPlan.Enums;
using PersonalPlan.Models;

namespace PersonalPlan.Services.Importers
{
    public class RestGeneralPlanImporter : BaseExcelImporter
    {
        public override bool IsMatch(IXLWorksheet ws)
        {
            var isRowFound = FindRowByText(ws, "Назва дысцыплiны") > 0;
            var isWorkPlan = ws.Name.ToLower() == "учебная работа (план)";
            return isRowFound && isWorkPlan;
        }
        public override YearLoadPack Import(IXLWorksheet ws, Faculty faculty)
        {
            var pack = new YearLoadPack();
            int autumnStart = FindRowByText(ws, "Назва дысцыплiны") + 1;
            int autumnEnd = FindRowByText(ws, "Усяго вучэбнай работы за I семестр запланавана");
            int springStart = autumnEnd + 1;
            int springEnd = FindRowByText(ws, "Усяго вучэбнай работы за II семестр запланавана");

            pack.AutumnTerm.Load = ParseRange(ws, autumnStart, autumnEnd);
            pack.SpringTerm.Load = ParseRange(ws, springStart, springEnd);
            return pack;
        }
        private List<StudyLoadItem> ParseRange(IXLWorksheet ws, int start, int end)
        {
            var items = new List<StudyLoadItem>();
            if (start <= 1 || end <= 1) return items;

            string currentDiscipline = string.Empty;

            for (int r = start; r < end; r++)
            {
                var row = ws.Row(r);

                var disciplineValue = row.Cell("D").GetString().Trim();

                if (!string.IsNullOrWhiteSpace(disciplineValue))
                {
                    currentDiscipline = disciplineValue;
                }

                if (string.IsNullOrEmpty(currentDiscipline) || currentDiscipline.Contains("Усяго"))
                    continue;

                var spec = row.Cell("F").GetString().Trim();
                var faculty = row.Cell("E").GetString().Trim();
                if (string.IsNullOrEmpty(spec)) continue;

                var item = new StudyLoadItem
                {
                    Discipline = currentDiscipline,
                    Speciality = spec,
                    Faculty = GetFacultyFromRussianString(faculty),
                    StudentsCount = ParseInt(row.Cell("I").GetString()),
                    Course = ExtractCourse(row.Cell("G").GetString().Trim())
                };

                MapHours(row, item);

                var existing = items.FirstOrDefault(x => x.Discipline == item.Discipline && x.Speciality == item.Speciality && x.StudentsCount == item.StudentsCount);
                if (existing != null)
                {
                    for (int i = 0; i < StudyLoadItem.HoursCount; i++) existing[i] += item[i];
                }
                else items.Add(item);
            }
            return items;
        }
        private void MapHours(IXLRow row, StudyLoadItem item)
        {
            var startCol = 10;
            item.Lectures = ParseDouble(row.Cell(startCol).GetString());   
            item.Labs = ParseDouble(row.Cell( startCol+1).GetString());   
            item.Practices = ParseDouble(row.Cell( startCol+2).GetString());   
            item.Consultations = ParseDouble(row.Cell( startCol+3).GetString());   
            item.Exams = ParseDouble(row.Cell( startCol+4).GetString());   
            item.Grades = ParseDouble(row.Cell( startCol+5).GetString());  
            item.CourseWork = ParseDouble(row.Cell( startCol+6).GetString());   
            item.CourseProject = ParseDouble(row.Cell( startCol+7).GetString());   
            item.RGR = ParseDouble(row.Cell( startCol+8).GetString());   
            item.Tests = ParseDouble(row.Cell( startCol+9).GetString());  
            item.ManufacturingPractice = ParseDouble(row.Cell(startCol+10).GetString());  

            item.Diploms = ParseDouble(row.Cell(startCol + 12).GetString());   
            item.Reviewing = ParseDouble(row.Cell(startCol + 13).GetString());
            item.DEK = ParseDouble(row.Cell(startCol + 14).GetString());  
        }
    }
}
