namespace PersonalPlan.Data
{
    public interface IDatabaseInitializer
    {
        Task<bool> InitializeAsync();
    }
}
