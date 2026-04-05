using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Newtonsoft.Json;
using PersonalPlan.Enums;
using PersonalPlan.Models;

namespace PersonalPlan.Data
{
    public class AppDbContext : IdentityDbContext<User>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<PersonalPlanPack> Plans { get; set; }
        public DbSet<TeacherInfo> Teachers { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            var settings = new JsonSerializerSettings
            {
                TypeNameHandling = TypeNameHandling.None,
                ReferenceLoopHandling = ReferenceLoopHandling.Ignore
            };

            var monthLoadComparer = CreateJsonValueComparer<Dictionary<Month, LoadPack>>(settings, () => new());
            var monthFactLoadComparer = CreateJsonValueComparer<Dictionary<Month, LoadPack>>(settings, () => new());
            var metodicalWorksComparer = CreateJsonValueComparer<List<PeriodWork>>(settings, () => new());
            var scienceWorksComparer = CreateJsonValueComparer<List<PeriodWork>>(settings, () => new());
            var leadershipWorkComparer = CreateJsonValueComparer<List<string>>(settings, () => new());
            var ideologyWorkComparer = CreateJsonValueComparer<List<string>>(settings, () => new());

            modelBuilder.Entity<PersonalPlanPack>(entity =>
            {
                modelBuilder.Entity<ScheduleItem>()
                    .HasOne<PersonalPlanPack>()
                    .WithMany(p => p.ScheduleItems)
                    .HasForeignKey(s => s.PersonalPlanPackId)
                    .OnDelete(DeleteBehavior.Cascade); // Удаляем план - удаляется и расписание

                entity.Property(p => p.Teacher).HasConversion(
                    v => JsonConvert.SerializeObject(v, settings),
                    v => JsonConvert.DeserializeObject<TeacherInfo>(v, settings) ?? new());

                entity.Property(p => p.YearLoad).HasConversion(
                    v => JsonConvert.SerializeObject(v, settings),
                    v => JsonConvert.DeserializeObject<YearLoadPack>(v, settings) ?? new());

                entity.Property(p => p.MonthLoad).HasConversion(
                    v => JsonConvert.SerializeObject(v, settings),
                    v => JsonConvert.DeserializeObject<Dictionary<Month, LoadPack>>(v, settings) ?? new())
                    .Metadata.SetValueComparer(monthLoadComparer);

                entity.Property(p => p.MonthFactLoad).HasConversion(
                    v => JsonConvert.SerializeObject(v, settings),
                    v => JsonConvert.DeserializeObject<Dictionary<Month, LoadPack>>(v, settings) ?? new())
                    .Metadata.SetValueComparer(monthFactLoadComparer);

                entity.Property(p => p.MetodicalWorks).HasConversion(
                    v => JsonConvert.SerializeObject(v, settings),
                    v => JsonConvert.DeserializeObject<List<PeriodWork>>(v, settings) ?? new())
                    .Metadata.SetValueComparer(metodicalWorksComparer);

                entity.Property(p => p.ScienceWorks).HasConversion(
                    v => JsonConvert.SerializeObject(v, settings),
                    v => JsonConvert.DeserializeObject<List<PeriodWork>>(v, settings) ?? new())
                    .Metadata.SetValueComparer(scienceWorksComparer);

                entity.Property(p => p.LeadershipWork).HasConversion(
                    v => JsonConvert.SerializeObject(v, settings),
                    v => JsonConvert.DeserializeObject<List<string>>(v, settings) ?? new())
                    .Metadata.SetValueComparer(leadershipWorkComparer);

                entity.Property(p => p.IdeologyWork).HasConversion(
                    v => JsonConvert.SerializeObject(v, settings),
                    v => JsonConvert.DeserializeObject<List<string>>(v, settings) ?? new())
                    .Metadata.SetValueComparer(ideologyWorkComparer);
            });

            base.OnModelCreating(modelBuilder);
        }

        private static ValueComparer<T> CreateJsonValueComparer<T>(
            JsonSerializerSettings settings,
            Func<T> defaultFactory)
            where T : class
        {
            return new ValueComparer<T>(
                (left, right) => SerializeOrDefault(left, settings, defaultFactory) ==
                                 SerializeOrDefault(right, settings, defaultFactory),
                value => SerializeOrDefault(value, settings, defaultFactory).GetHashCode(),
                value => JsonConvert.DeserializeObject<T>(
                             SerializeOrDefault(value, settings, defaultFactory),
                             settings) ?? defaultFactory());
        }

        private static string SerializeOrDefault<T>(
            T? value,
            JsonSerializerSettings settings,
            Func<T> defaultFactory)
            where T : class
        {
            return JsonConvert.SerializeObject(value ?? defaultFactory(), settings);
        }

        public override async Task<int> SaveChangesAsync(
            CancellationToken cancellationToken = default)
        {
            return await base.SaveChangesAsync(cancellationToken);
        }
    }
}
