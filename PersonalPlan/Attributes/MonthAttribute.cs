using System;

namespace PersonalPlan.Attributes;

[AttributeUsage(AttributeTargets.Field)]
public class MonthAttribute : Attribute
{
    public string Title { get; }
    /// <summary>
    /// 0 - первый семестр
    /// 1 - последний месяц первого семестра
    /// 2 - второй семестр
    /// 3 - последний месяц второго семестра
    /// </summary>
    public byte TermState { get; }
    public string TermName { get =>  $"{(TermState<=1? "Восеньскi" : "Веснавы")} семестр"; }
    public string PageTitle { get =>  $"VII. ВУЧЭБНАЯ РАБОТА (ВЫКАНАННЕ) {(TermState <= 1 ? "I" : "II")} СЕМЕСТР"; }
    public int MonthNumber { get; set; }

    public MonthAttribute(string belarusTitle, byte term, int monthNumber)
    {
        Title = belarusTitle;
        TermState = term;
        MonthNumber = monthNumber;
    }
}