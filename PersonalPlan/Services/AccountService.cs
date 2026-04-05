using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PersonalPlan.Data;
using PersonalPlan.Models;
using PersonalPlan.Models.Forms;

namespace PersonalPlan.Services
{
    public class AccountService
    {
        private readonly UserManager<User> _userManager;
        private readonly SignInManager<User> _signInManager;
        private readonly IDbContextFactory<AppDbContext> _dbFactory;

        public AccountService(
            UserManager<User> userManager,
            SignInManager<User> signInManager,
            IDbContextFactory<AppDbContext> dbFactory)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _dbFactory = dbFactory;
        }

        public async Task<IdentityResult> RegisterTeacherAsync(RegisterModel model)
        {
            await using var context = await _dbFactory.CreateDbContextAsync();

            var teacher = new TeacherInfo
            {
                FullName = model.FullName,
                Department = model.Department,
                Faculty = model.Faculty,
                Position = model.Position,
                DepartmentHead = model.DepartmentHead,
                AcademicDegree = model.AcademicDegree,
                AcademicTitle = model.AcademicTitle,
            };

            context.Teachers.Add(teacher);
            await context.SaveChangesAsync();

            var user = new User
            {
                UserName = model.Email,
                Email = model.Email,
                TeacherInfoId = teacher.Id
            };

            var result = await _userManager.CreateAsync(user, model.Password);

            if (!result.Succeeded)
            {
                context.Teachers.Remove(teacher);
                await context.SaveChangesAsync();
            }

            return result;
        }

        public async Task<SignInResult> LoginAsync(string email, string password)
        {
            return await _signInManager.PasswordSignInAsync(email, password, isPersistent: false, lockoutOnFailure: false);
        }

        public async Task LogoutAsync()
        {
            await _signInManager.SignOutAsync();
        }
    }
}