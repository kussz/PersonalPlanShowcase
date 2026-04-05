namespace PersonalPlan.Models
{
    public class YearLoadPack
    {
        public LoadPack AutumnTerm { get; set; } = new();
        public LoadPack SpringTerm { get; set; } = new();
    }
}
