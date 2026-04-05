using PersonalPlan.Enums;
using System.Collections.Generic;

namespace PersonalPlan.Models
{
    public class LoadPack
    {
        public List<StudyLoadItem> Load { get; set; } = new List<StudyLoadItem>();


        public StudyLoadItem TotalLoad
        {
            get
            {
                var totals = new StudyLoadItem
                {
                    Discipline = "Итого",
                    Faculty = Faculty.None,
                    Speciality = string.Empty
                };

                if (Load == null || Load.Count == 0)
                    return totals;

                foreach (var i in Load)
                {
                    for (int j = 0; j < StudyLoadItem.HoursCount; j++)
                        totals[j] += i[j];
                    //totals.TotalFact += i.TotalFact;
                }

                return totals;
            }
        }
        
    }
}
