using PersonalPlan.Enums;

namespace PersonalPlan.Models
{
    public class ScheduleItem
    {
        public int Id { get; set; }   
        public int PersonalPlanPackId { get; set; }   
        public bool IsAutumn { get; set; }        
        public string Discipline { get; set; } = "";
        public string Speciality { get; set; } = "";    
        public StudyWorkType WorkType { get; set; } = StudyWorkType.Lecture;
        public DayOfWeek DayOfWeek { get; set; } = DayOfWeek.Monday;
        public double Hours { get; set; } = 2;         
        public ScheduleFrequency Frequency { get; set; } = ScheduleFrequency.EveryWeek;
        public override string ToString()
        {
            return $"{Discipline} - {Speciality}";
        }

        public bool IsMatchingLoadItem(StudyLoadItem etalon)
        {
            if (etalon.Discipline != Discipline) return false;

            var etalonGroups = (etalon.Speciality ?? "").Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
            var itemGroups = (Speciality ?? "").Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);

            if (!etalonGroups.Intersect(itemGroups).Any()) return false;

            return WorkType switch
            {
                StudyWorkType.Lecture => etalon.Lectures > 0,
                StudyWorkType.Laboratory => etalon.Labs > 0,
                StudyWorkType.Practice => etalon.Practices > 0,
                _ => false
            };
        }
    }
}
