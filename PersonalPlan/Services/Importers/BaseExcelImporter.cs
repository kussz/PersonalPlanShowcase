using ClosedXML.Excel;
using PersonalPlan.Enums;
using PersonalPlan.Extensions;
using PersonalPlan.Models;
using System.Text.RegularExpressions;

namespace PersonalPlan.Services.Importers
{
    public abstract class BaseExcelImporter
    {
        public abstract bool IsMatch(IXLWorksheet ws);

        public abstract YearLoadPack Import(IXLWorksheet ws, Faculty faculty);

        protected int FindRowByText(IXLWorksheet ws, string text)
        {
            var cell = ws.CellsUsed(c => c.GetString().Contains(text, StringComparison.OrdinalIgnoreCase)).FirstOrDefault();
            return cell?.Address.RowNumber ?? 0;
        }

        protected double ParseDouble(string val)
        {
            if (string.IsNullOrWhiteSpace(val)) return 0;
            val = val.Replace('.', ',');
            return double.TryParse(val, out double res) ? res : 0;
        }

        protected int ParseInt(string val)
        {
            return int.TryParse(val, out int res) ? res : 0;
        }
        protected int ExtractCourse(string specialityStr)
        {
            if (string.IsNullOrWhiteSpace(specialityStr)) return 0;

            int dashIndex = specialityStr.IndexOf('-');
            if (dashIndex != -1 && dashIndex < specialityStr.Length - 1)
            {
                char courseChar = specialityStr[dashIndex + 1];
                if (char.IsDigit(courseChar)) return (int)char.GetNumericValue(courseChar);
            }

            var romanMatch = Regex.Match(specialityStr, @"\b(VI|V|IV|III|II|I)\b", RegexOptions.IgnoreCase);
            if (romanMatch.Success)
            {
                return romanMatch.Value.ToUpper() switch
                {
                    "I" => 1,
                    "II" => 2,
                    "III" => 3,
                    "IV" => 4,
                    "V" => 5,
                    "VI" => 6,
                    _ => 0
                };
            }

            var digitMatch = Regex.Match(specialityStr, @"\d");
            if (digitMatch.Success)
            {
                return int.Parse(digitMatch.Value);
            }

            return 0;
        }
        protected Faculty GetFacultyFromRussianString(string faculty)
        {
            faculty = new string(faculty.Where(c => !char.IsLower(c)).ToArray());
            var allFaculties = Enum.GetValues<Faculty>().ToList();
            var foundFaculty = allFaculties.FirstOrDefault(f => f.GetAbbr() == faculty, Faculty.None);
            return foundFaculty;
        }
    }
}