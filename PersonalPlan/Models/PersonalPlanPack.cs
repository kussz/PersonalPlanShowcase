using PersonalPlan.Enums;
using System.ComponentModel.DataAnnotations.Schema;

namespace PersonalPlan.Models
{
    public class PersonalPlanPack
    {
        public int Id { get; set; }

        public string UserId { get; set; } = string.Empty; // Ссылка на Identity User

        public int TeacherInfoId { get; set; }
        public TeacherInfo Teacher { get; set; } = null!; // Данные подтянутся из БД
        public int StartYear { get; set; } = DateTime.Now.Year -(DateTime.Now.Month<8?1:0);
        public YearLoadPack YearLoad { get; set; } = new YearLoadPack();
        public Dictionary<Month, LoadPack> MonthLoad { get; set; } = new();
        public Dictionary<Month, LoadPack> MonthFactLoad { get; set; } = new();
        public List<PeriodWork> MetodicalWorks {  get; set; } = new();
        public List<PeriodWork> ScienceWorks { get; set; } = new();
        public List<string> LeadershipWork { get; set; } = new();
        public List<string> IdeologyWork { get; set; } = new();

        public List<ScheduleItem> ScheduleItems { get; set; } = new();

        [NotMapped]
        public List<ScheduleItem> AutumnSchedule => ScheduleItems.Where(x => x.IsAutumn).ToList();

        [NotMapped]
        public List<ScheduleItem> SpringSchedule => ScheduleItems.Where(x => !x.IsAutumn).ToList();

    }
}
