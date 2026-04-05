using ClosedXML.Excel;
using PersonalPlan.Enums;
using PersonalPlan.Models;
namespace PersonalPlan.Services.Importers;

public class FAISHoursImporter : BaseExcelImporter
{
    public override bool IsMatch(IXLWorksheet ws)
    {
        var isRowFound = FindRowByText(ws, "ОСЕННИЙ СЕМЕСТР") > 0;
        var isNotWorkPlan = ws.Name.ToLower() != "учебная работа (план)";
        return isRowFound && isNotWorkPlan;
    }

    public override YearLoadPack Import(IXLWorksheet ws, Faculty faculty)
    {
        var pack = new YearLoadPack();
        int autumnStart = FindRowByText(ws, "ОСЕННИЙ СЕМЕСТР") + 1;
        int autumnEnd = FindRowByText(ws, "Итого осень");
        int springStart = FindRowByText(ws, "ВЕСЕННИЙ СЕМЕСТР") + 1;
        int springEnd = FindRowByText(ws, "Итого весна");

        pack.AutumnTerm.Load = ParseRange(ws, autumnStart, autumnEnd, faculty);
        pack.SpringTerm.Load = ParseRange(ws, springStart, springEnd, faculty);
        return pack;
    }

    private List<StudyLoadItem> ParseRange(IXLWorksheet ws, int start, int end, Faculty faculty)
    {
        var items = new List<StudyLoadItem>();
        if (start <= 1 || end <= 1) return items;

        for (int r = start; r < end; r++)
        {
            var row = ws.Row(r);
            var discipline = row.Cell("B").GetString().Trim();
            if (string.IsNullOrEmpty(discipline) || discipline.Contains("Итого")) continue;

            var spec = row.Cell("C").GetString().Trim();
            var item = new StudyLoadItem
            {
                Discipline = discipline,
                Speciality = spec,
                Faculty = faculty,
                StudentsCount = ParseInt(row.Cell("D").GetString()),
                Course = ExtractCourse(spec)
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