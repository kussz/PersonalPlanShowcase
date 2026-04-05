using PersonalPlan.Enums;

namespace PersonalPlan.Models.DTO
{
    public class ScheduleOptionDTO
    {
        public string Id { get; }
        public string Discipline { get; }
        public string Speciality { get; }
        public StudyWorkType Type { get; }
        public string DisplayName { get; }

        public ScheduleOptionDTO(StudyLoadItem d, StudyWorkType type)
        {
            Discipline = d.Discipline;
            Speciality = d.Speciality;
            Type = type;

            Id = $"{Discipline}_{Speciality}_{Type}".GetHashCode().ToString();

            string typePrefix = type switch
            {
                StudyWorkType.Lecture => "лекц.",
                StudyWorkType.Laboratory => "лаб.",
                StudyWorkType.Practice => "пр.",
                _ => ""
            };
            DisplayName = $"{typePrefix} ({Speciality}) - {Discipline}";
        }
    }
}
