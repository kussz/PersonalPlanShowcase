using System;

namespace PersonalPlan.Attributes;

[AttributeUsage(AttributeTargets.Field)] 
public class FacultyInfoAttribute : Attribute
{
    public string Nominative { get; } 
    public string Genitive { get; }   
    public string Abbr { get; }       

    public FacultyInfoAttribute(string abbr, string nominative, string genitive)
    {
        Abbr = abbr;
        Nominative = nominative;
        Genitive = genitive;
    }
}