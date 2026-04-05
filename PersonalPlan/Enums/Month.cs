using PersonalPlan.Attributes;

namespace PersonalPlan.Enums
{
    public enum Month
    {
        [Month("Верасень",0,9)]
        September,
        [Month("Кастрычнiк", 0,10)]
        October,
        [Month("Лiстапад", 0, 11)]
        November,
        [Month("Снежань", 0, 12)]
        December,
        [Month("Студзень", 1,1)]
        January,

        [Month("Люты", 2,2)]
        February,
        [Month("Сакавiк", 2,3)]
        March,
        [Month("Красавiк", 2,4)]
        April,
        [Month("Май", 2,5)]
        May,
        [Month("Чэрвень", 2,6)]
        June,
        [Month("Лiпень", 3,7)]
        July,

        

    }
}
