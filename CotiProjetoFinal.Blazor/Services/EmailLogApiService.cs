using System.Net.Http.Json;
using CotiProjetoFinal.Blazor.Models;

namespace CotiProjetoFinal.Blazor.Services
{
    public class EmailLogApiService
    {
        private readonly HttpClient _http;

        public EmailLogApiService(HttpClient http)
        {
            _http = http;
        }

        public async Task<List<EmailLogModel>> ListarRecentesAsync(int limite = 50)
        {
            return await _http.GetFromJsonAsync<List<EmailLogModel>>($"api/logs?limite={limite}") ?? [];
        }
    }
}
