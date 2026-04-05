using Microsoft.EntityFrameworkCore;
using PersonalPlan.Data;
using PersonalPlan.Models;

namespace PersonalPlan.Services
{
    public class PlanService
    {
        private readonly IDbContextFactory<AppDbContext> _dbFactory;

        public PlanService(IDbContextFactory<AppDbContext> dbFactory)
        {
            _dbFactory = dbFactory;
        }

        public async Task<List<PersonalPlanPack>> GetUserPlansAsync(string userId)
        {
            await using var context = await _dbFactory.CreateDbContextAsync();
            return await context.Plans
                .Include(p => p.ScheduleItems)
                .Where(p => p.UserId == userId)
                .OrderByDescending(p => p.StartYear)
                .ToListAsync();
        }

        public async Task SavePlanAsync(PersonalPlanPack plan)
        {
            await using var context = await _dbFactory.CreateDbContextAsync();

            if (plan.Id == 0)
            {
                if (plan.Teacher != null)
                {
                    context.Attach(plan.Teacher);
                }
                context.Plans.Add(plan);
            }
            else
            {
                context.Plans.Update(plan);
            }

            await context.SaveChangesAsync();
        }

        public async Task DeletePlanAsync(int planId)
        {
            await using var context = await _dbFactory.CreateDbContextAsync();
            var plan = await context.Plans.FindAsync(planId);
            if (plan != null)
            {
                context.Plans.Remove(plan);
                await context.SaveChangesAsync();
            }
        }
        public PersonalPlanPack CreateEmptyPlan(string userId, TeacherInfo masterProfile)
        {
            var calculator = new DataCalculator();

            return new PersonalPlanPack
            {
                UserId = userId,
                TeacherInfoId = masterProfile.Id,
                MonthLoad = calculator.GetEmptyLoad(),
                MonthFactLoad = calculator.GetEmptyLoad(),

                Teacher = new TeacherInfo
                {
                    FullName = masterProfile.FullName,
                    Department = masterProfile.Department,
                    DepartmentHead = masterProfile.DepartmentHead,
                    Faculty = masterProfile.Faculty,
                    Position = masterProfile.Position, 
                    AcademicTitle = masterProfile.AcademicTitle,
                    AcademicDegree = masterProfile.AcademicDegree
                }

            };
        }
    }
}