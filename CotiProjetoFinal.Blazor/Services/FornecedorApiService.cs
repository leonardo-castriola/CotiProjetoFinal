using System.Net.Http.Json;
using CotiProjetoFinal.Blazor.Models;

namespace CotiProjetoFinal.Blazor.Services
{
    public class FornecedorApiService
    {
        private readonly HttpClient _http;

        public FornecedorApiService(HttpClient http)
        {
            _http = http;
        }

        public async Task<List<FornecedorModel>> ListarTodosAsync()
        {
            return await _http.GetFromJsonAsync<List<FornecedorModel>>("api/fornecedores") ?? [];
        }

        public async Task<FornecedorModel?> ObterPorIdAsync(Guid id)
        {
            var response = await _http.GetAsync($"api/fornecedores/{id}");
            if (!response.IsSuccessStatusCode) return null;

            return await response.Content.ReadFromJsonAsync<FornecedorModel>();
        }

        public async Task<bool> CadastrarAsync(FornecedorModel model)
        {
            var response = await _http.PostAsJsonAsync("api/fornecedores", new { nome = model.Nome });
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> AtualizarAsync(FornecedorModel model)
        {
            var response = await _http.PutAsJsonAsync("api/fornecedores", new { id = model.Id, nome = model.Nome });
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> ExcluirAsync(Guid id)
        {
            var response = await _http.DeleteAsync($"api/fornecedores/{id}");
            return response.IsSuccessStatusCode;
        }
    }
}