using ClosedXML.Excel;
using PersonalPlan.Enums;
using PersonalPlan.Models;
using PersonalPlan.Services.Importers;

public class ExcelImportRouter
{
    private readonly List<BaseExcelImporter> _availableImporters;

    public ExcelImportRouter()
    {
        _availableImporters = new List<BaseExcelImporter>
        {
            new FAISHoursImporter(),
            new FAISNewGeneralPlanImporter(),
            new RestGeneralPlanImporter(),

            new FAISOldGeneralPlanImporter(),
        };
    }

    public List<string> GetSheetNames(Stream stream)
    {
        using var workbook = new XLWorkbook(stream);
        return workbook.Worksheets.Select(x => x.Name).ToList();
    }

    public YearLoadPack ImportFromExcel(Stream stream, string sheetName, Faculty faculty = Faculty.None)
    {
        using var workbook = new XLWorkbook(stream);
        var ws = workbook.Worksheet(sheetName);

        var importer = _availableImporters.FirstOrDefault(i => i.IsMatch(ws));

        if (importer == null)
            throw new Exception("Формат данного листа не распознан системой.");

        return importer.Import(ws, faculty);
    }
}