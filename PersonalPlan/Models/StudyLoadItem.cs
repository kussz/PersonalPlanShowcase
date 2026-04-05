using Newtonsoft.Json;
using PersonalPlan.Enums;
using System.ComponentModel.DataAnnotations.Schema;

namespace PersonalPlan.Models
{
    [JsonObject(MemberSerialization.OptOut)]
    public class StudyLoadItem : IEnumerable<double>
    {
        // Поля для БД
        public int Id { get; set; }
        public int PersonalPlanPackId { get; set; }
        public string Discipline { get; set; } = "";
        public Faculty Faculty { get; set; } = Faculty.None;
        public string Speciality { get; set; } = "";
        public int Course { get; set; }
        public int GroupsCount => Speciality.Split(",").Length;
        public int StudentsCount { get; set; }

        // --- ГРУППА ЧАСОВ (Named Properties) ---
        public double Lectures { get; set; }
        public double Labs { get; set; }
        public double Practices { get; set; }
        public double Consultations { get; set; }
        public double Exams { get; set; }
        public double Grades { get; set; }
        public double CourseWork { get; set; }
        public double CourseProject { get; set; }
        public double RGR { get; set; }
        public double Tests { get; set; }
        public double ManufacturingPractice { get; set; }
        public double Diploms { get; set; }
        public double Reviewing { get; set; }
        public double DEK { get; set; }
               


        public const int HoursCount = 14;

        [NotMapped]
        public double this[int index]
        {
            get => index switch
            {
                0 => Lectures,
                1 => Labs,
                2 => Practices,
                3 => Consultations,
                4 => Exams,
                5 => Grades,
                6 => CourseWork,
                7 => CourseProject,
                8 => RGR,
                9 => Tests,
                10 => ManufacturingPractice,
                11 => Diploms,
                12 => Reviewing,
                13 => DEK,
                _ => throw new IndexOutOfRangeException()
            };
            set
            {
                switch (index)
                {
                    case 0: Lectures = value; break;
                    case 1: Labs = value; break;
                    case 2: Practices = value; break;
                    case 3: Consultations = value; break;
                    case 4: Exams = value; break;
                    case 5: Grades = value; break;
                    case 6: CourseWork = value; break;
                    case 7: CourseProject = value; break;
                    case 8: RGR = value; break;
                    case 9: Tests = value; break;
                    case 10: ManufacturingPractice = value; break;
                    case 11: Diploms = value; break;
                    case 12: Reviewing = value; break;
                    case 13: DEK = value; break;
                    default: throw new IndexOutOfRangeException();
                }
            }
        }

        public double Total => this.Sum();

        public static StudyLoadItem operator +(StudyLoadItem a, StudyLoadItem b)
        {
            var result = new StudyLoadItem
            {
                Discipline = a.Discipline,
                Faculty = a.Faculty,
            };

            for (int i = 0; i < HoursCount; i++)
            {
                result[i] = a[i] + b[i];
            }

            //result.TotalFact = a.TotalFact + b.TotalFact;
            return result;
        }
        public IEnumerator<double> GetEnumerator()
        {
            for (int i = 0; i < HoursCount; i++)
            {
                yield return this[i];
            }
        }

        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}