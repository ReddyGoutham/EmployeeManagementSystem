using System.Net.Http;
using System.Threading.Tasks;


namespace EmployeeManagementSystem.Services
{

    public class ApiService
    {
        private readonly HttpClient _httpClient;

        public ApiService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<string> GetDataAsync(string url)
        {
            // Make async GET request
            HttpResponseMessage response = await _httpClient.GetAsync(url);

            response.EnsureSuccessStatusCode();

            // Read response as string asynchronously
            string data = await response.Content.ReadAsStringAsync();
            return data;
        }
    }

}
