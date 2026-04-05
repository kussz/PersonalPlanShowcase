using Newtonsoft.Json.Linq;
using PersonalPlan.Enums;
using PersonalPlan.Models;

namespace PersonalPlan.Services
{
    public class ScheduleImporter
    {
        private readonly IHttpClientFactory _clientFactory;
        public ScheduleImporter(IHttpClientFactory factory)
        {
            _clientFactory = factory;
        }
        public async Task<List<ScheduleItem>> ImportSchedule(PersonalPlanPack plan, bool isAutumn)
        {
            using HttpClient httpClient = _clientFactory.CreateClient();
            httpClient.Timeout = TimeSpan.FromSeconds(30);
            var proxy = new ProxyService(httpClient);
            var uri = new Uri($"https://sc.gstu.by/api/schedules/autocomplete?q={Uri.EscapeDataString(plan.Teacher.FullName)}");
            //var response = await proxy.GetAsync(uri);
            var response = await httpClient.GetAsync(uri);
            var content = await response.Content.ReadAsStringAsync();
            var teacherObject = JObject.Parse(content);

            var teacherToken = teacherObject["data"]?["teachers"]?.FirstOrDefault();
            if (teacherToken == null) return new List<ScheduleItem>();

            string slug = (string)teacherToken["slug"];
            Console.WriteLine(slug);

            uri = new Uri($"https://sc.gstu.by/api/schedules/teacher/{slug}");
            //response = await proxy.GetAsync(uri);
            response = await httpClient.GetAsync(uri);

            content = await response.Content.ReadAsStringAsync();
            Console.WriteLine(content);

            var jObject = JObject.Parse(content);
            var lessons = jObject["data"]?["scheduleItems"];
            if (lessons == null) return new List<ScheduleItem>();

            var items = new List<ScheduleItem>();
            var editingTermLoad = isAutumn ? plan.YearLoad.AutumnTerm.Load : plan.YearLoad.SpringTerm.Load;

            foreach (var lesson in lessons)
            {
                var item = GetScheduleItem(lesson, isAutumn);
                


                var match = editingTermLoad.FirstOrDefault(etalon =>
                    item.IsMatchingLoadItem(etalon));

                if (match != null)
                {
                    item.Discipline = match.Discipline;
                    item.Speciality = match.Speciality;
                    items.Add(item);
                }
                else
                {
                    Console.WriteLine($"(нет)");
                }
            }
            return items;

        }
        
        private ScheduleItem? GetScheduleItem(JToken token, bool isAutumn)
        {
            try
            {
                var lessonTypes = new Dictionary<string, StudyWorkType>(StringComparer.OrdinalIgnoreCase)
        {
            {"пр", StudyWorkType.Practice },
            {"лек", StudyWorkType.Lecture},
            {"лаб", StudyWorkType.Laboratory },
        };

                var frequencies = new Dictionary<string, ScheduleFrequency>(StringComparer.OrdinalIgnoreCase)
        {
            {"ALL", ScheduleFrequency.EveryWeek},
            {"EVEN", ScheduleFrequency.AboveLine },
            {"ODD", ScheduleFrequency.BelowLine},
        };

                string? subjectName = token["subject"]?["name"]?.ToString();
                var shortNameToken = token.SelectToken("lessonType.shortName");
                string? typeShortName = shortNameToken?.ToString();
                Console.WriteLine(typeShortName);
                string? dayStr = token["dayOfWeek"]?.ToString();
                string? weekType = token["weekType"]?.ToString();
                string? groups = string.Join(", ", token["groups"]?.Select(g => g["name"]?.ToString()).Where(g => !string.IsNullOrEmpty(g)) ?? Array.Empty<string>());

                if (string.IsNullOrEmpty(subjectName)) throw new Exception("Отсутствует название дисциплины (subject.name)");
                if (string.IsNullOrEmpty(typeShortName)) throw new Exception("Отсутствует тип занятия (lessonType.shortName)");
                if (string.IsNullOrEmpty(dayStr)) throw new Exception("Отсутствует день недели (dayOfWeek)");
                if (string.IsNullOrEmpty(weekType)) throw new Exception("Отсутствует тип недели (weekType)");

                return new ScheduleItem
                {
                    Hours = 2,
                    IsAutumn = isAutumn,
                    Discipline = subjectName,
                    Speciality = groups,
                    WorkType = lessonTypes.GetValueOrDefault(typeShortName, StudyWorkType.Lecture),
                    DayOfWeek = Enum.Parse<DayOfWeek>(dayStr, ignoreCase: true),
                    Frequency = frequencies.GetValueOrDefault(weekType, ScheduleFrequency.EveryWeek),
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Ошибка импорта занятия]: {ex.Message}. Данные токена: {token.ToString(Newtonsoft.Json.Formatting.None)}");
                return null;       
            }
        }
    }
}