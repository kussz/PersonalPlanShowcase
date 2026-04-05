using PersonalPlan.Enums;
using System.ComponentModel.DataAnnotations;

namespace PersonalPlan.Models.Forms
{
    public class RegisterModel
    {
        [Required(ErrorMessage = "Email обязателен")]
        [EmailAddress(ErrorMessage = "Некорректный формат Email")]
        public string Email { get; set; } = "";

        [Required(ErrorMessage = "Пароль обязателен")]
        [MinLength(6, ErrorMessage = "Пароль должен быть не менее 6 символов")]
        public string Password { get; set; } = "";

        [Compare("Password", ErrorMessage = "Пароли не совпадают")]
        public string ConfirmPassword { get; set; } = "";

        [Required(ErrorMessage = "ФИО обязательно")]
        public string FullName { get; set; } = "";

        public string Department { get; set; } = "";
        public string DepartmentHead { get; set; } = "";
        public Faculty Faculty { get; set; } = Faculty.FAIS;
        public string Position { get; set; } = "";
        public string AcademicDegree { get; set; } = "";
        public string AcademicTitle { get; set; } = "";
    }
}
