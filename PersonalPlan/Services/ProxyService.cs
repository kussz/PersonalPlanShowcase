namespace PersonalPlan.Services
{
    public class ProxyService
    {
        private readonly HttpClient _httpClient;
        private const string YandexFunctionUrl = "https://functions.yandexcloud.net/d4et0p0a1gso0li12043";

        public ProxyService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<HttpResponseMessage> GetAsync(Uri vuzApiUrl)
        {
            var request = new HttpRequestMessage(HttpMethod.Get, YandexFunctionUrl);

            request.Headers.Add("x-target-url", vuzApiUrl.AbsoluteUri);
            request.Headers.Add("x-secret-key", "a68654356");

            var response = await _httpClient.SendAsync(request);
            response.EnsureSuccessStatusCode();

            return response;
        }
    }
}
