using Microsoft.AspNetCore.Identity;

namespace PersonalPlan.Models
{
    public class User : IdentityUser
    {
        public int? TeacherInfoId { get; set; }
        public TeacherInfo? TeacherInfo { get; set; }
    }
}
