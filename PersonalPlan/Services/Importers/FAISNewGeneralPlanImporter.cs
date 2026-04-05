using ClosedXML.Excel;
using PersonalPlan.Enums;
using PersonalPlan.Models;
namespace PersonalPlan.Services.Importers;

public class FAISNewGeneralPlanImporter : BaseExcelImporter
{
    public override bool IsMatch(IXLWorksheet ws)
    {
        var isRowFound = FindRowByText(ws, "Назва дысцыплiны") > 0;
        var isRow2Found = FindRowByText(ws, "__GENERATED__") > 0;
        var isNotWorkPlan = ws.Name.ToLower() != "учебная работа (план)";
        return isRowFound && isNotWorkPlan && isRow2Found;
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

        for (int r = start; r < end; r++)
        {
            var row = ws.Row(r);
            var discipline = row.Cell("D").GetString().Trim();
            var faculty = row.Cell("E").GetString().Trim();

            if (string.IsNullOrEmpty(discipline) || discipline.Contains("Итого")) continue;

            var spec = row.Cell("F").GetString().Trim();
            var item = new StudyLoadItem
            {
                Discipline = discipline,
                Speciality = spec,
                Faculty = GetFacultyFromRussianString(faculty),
                StudentsCount = ParseInt(row.Cell("I").GetString()),
                Course = ExtractCourse(row.Cell("G").GetString())
            };

            for (int i = 0; i < StudyLoadItem.HoursCount; i++)
                item[i] = ParseDouble(row.Cell(5 + i).GetString());

            var existing = items.FirstOrDefault(x => x.Discipline == item.Discipline && x.Speciality == item.Speciality && x.StudentsCount == item.StudentsCount);
            if (existing != null)
            {
                for (int i = 0; i < StudyLoadItem.HoursCount; i++) existing[i] += item[i];
            }
            else items.Add(item);
        }
        return items;
    }
}