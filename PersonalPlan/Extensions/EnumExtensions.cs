using PersonalPlan.Attributes;
using PersonalPlan.Enums; // Не забудьте подключить ваш namespace с Enum
using System;
using System.Linq;
using System.Reflection;

namespace PersonalPlan.Extensions
{
    public static class EnumExtensions
    {
        public static int GetMonthNumber(this Month month)
        {
            var number = GetAttribute<MonthAttribute>(month);
            return number?.MonthNumber ?? 1;
        }
        public static string GetPageTitle(this Month value)
        {
            var attr = GetAttribute<MonthAttribute>(value);
            return attr?.PageTitle ?? value.ToString();
        }
        public static string GetTermString(this Month value)
        {
            var attr = GetAttribute<MonthAttribute>(value);
            return attr?.TermName ?? value.ToString();
        }
        public static int GetTermState(this Month value)
        {
            var attr = GetAttribute<MonthAttribute>(value);
            return attr?.TermState ?? 0;
        }
        public static bool IsAutumn(this Month value)
        {
            var attr = GetAttribute<MonthAttribute>(value);
            return attr?.TermState <= 1;
        }
        public static string GetBelName(this Month value)
        {
            var attr = GetAttribute<MonthAttribute>(value);
            return attr?.Title ?? value.ToString();
        }
        public static string GetName(this Faculty value)
        {
            var attr = GetAttribute<FacultyInfoAttribute>(value);
            return attr?.Nominative ?? value.ToString(); 
        }

        public static string GetGenitive(this Faculty value)
        {
            var attr = GetAttribute<FacultyInfoAttribute>(value);
            return attr?.Genitive ?? value.ToString();
        }

        public static string GetAbbr(this Faculty value)
        {
            var attr = GetAttribute<FacultyInfoAttribute>(value);
            return attr?.Abbr ?? value.ToString();
        }

        private static T? GetAttribute<T>(Enum enumValue) where T : Attribute
        {
            var type = enumValue.GetType();

            var memberInfo = type.GetMember(enumValue.ToString()).FirstOrDefault();

            return memberInfo?.GetCustomAttribute<T>();
        }
    }
}