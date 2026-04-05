using Microsoft.EntityFrameworkCore;
using PersonalPlan.Data;
using PersonalPlan.Models;

namespace PersonalPlan.Services
{
    public class TeacherService
    {
        private readonly IDbContextFactory<AppDbContext> _dbFactory;

        public TeacherService(IDbContextFactory<AppDbContext> dbFactory)
        {
            _dbFactory = dbFactory;
        }

        public async Task<TeacherInfo?> GetTeacherByUserIdAsync(string userId)
        {
            await using var context = await _dbFactory.CreateDbContextAsync();
            var user = await context.Users
                .Include(u => u.TeacherInfo)
                .FirstOrDefaultAsync(u => u.Id == userId);

            return user?.TeacherInfo;
        }

        public async Task UpdateTeacherProfileAsync(string userId, TeacherInfo updatedTeacher)
        {
            await using var context = await _dbFactory.CreateDbContextAsync();

            var user = await context.Users.FirstOrDefaultAsync(u => u.Id == userId);
            if (user == null || user.TeacherInfoId == null) throw new Exception("Профиль не найден");

            updatedTeacher.Id = user.TeacherInfoId.Value;

            context.Teachers.Update(updatedTeacher);
            await context.SaveChangesAsync();
        }
        public async Task SaveProfileAsync(string userId, TeacherInfo teacher)
        {
            await using var context = await _dbFactory.CreateDbContextAsync();
            var dbUser = await context.Users
                .Include(u => u.TeacherInfo)
                .FirstOrDefaultAsync(u => u.Id == userId);

            if (dbUser == null) throw new Exception("Пользователь не найден");

            if (dbUser.TeacherInfo == null)
            {
                context.Teachers.Add(teacher);
                await context.SaveChangesAsync();
                dbUser.TeacherInfoId = teacher.Id;
            }
            else
            {
                context.Entry(dbUser.TeacherInfo).CurrentValues.SetValues(teacher);
            }

            await context.SaveChangesAsync();
        }
    }
}