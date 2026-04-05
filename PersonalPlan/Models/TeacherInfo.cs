using PersonalPlan.Enums;
using System.ComponentModel.DataAnnotations.Schema;

namespace PersonalPlan.Models
{
    public class TeacherInfo
    {
        public int Id { get; set; } 
        public string FullName { get; set; } = "";
        [NotMapped]
        public string ShortFIO {  get { 
                var fio = FullName.Split(' ');
                return $"{fio[0]} {fio[1][0]}. {fio[2][0]}.";
            } }
        public string Department { get; set; } = "Информационные технологии";
        public string DepartmentHead { get; set; } = "Курочка К. С.";
        public Faculty Faculty { get; set; } = Faculty.FAIS;
        public string Position { get; set; } = "Доцент";
        public string AcademicTitle { get; set; } = "к.т.н.";
        public string AcademicDegree { get; set; } = "Доцент";

        public List<PersonalPlanPack> Plans { get; set; } = new();
    }
}
