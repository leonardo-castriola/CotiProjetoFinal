using System.Net.Http.Json;
using CotiProjetoFinal.Blazor.Models;

namespace CotiProjetoFinal.Blazor.Services
{
    public class ProdutoApiService
    {
        private readonly HttpClient _http;

        public ProdutoApiService(HttpClient http)
        {
            _http = http;
        }

        public async Task<List<ProdutoModel>> ListarTodosAsync()
        {
            return await _http.GetFromJsonAsync<List<ProdutoModel>>("api/produtos") ?? [];
        }

        public async Task<ProdutoModel?> ObterPorIdAsync(Guid id)
        {
            var response = await _http.GetAsync($"api/produtos/{id}");
            if (!response.IsSuccessStatusCode) return null;

            return await response.Content.ReadFromJsonAsync<ProdutoModel>();
        }

        public async Task<bool> CadastrarAsync(ProdutoModel model)
        {
            var response = await _http.PostAsJsonAsync("api/produtos", new
            {
                nome = model.Nome,
                preco = model.Preco,
                quantidade = model.Quantidade,
                fornecedorId = model.FornecedorId
            });
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> AtualizarAsync(ProdutoModel model)
        {
            var response = await _http.PutAsJsonAsync("api/produtos", new
            {
                id = model.Id,
                nome = model.Nome,
                preco = model.Preco,
                quantidade = model.Quantidade,
                fornecedorId = model.FornecedorId
            });
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> ExcluirAsync(Guid id)
        {
            var response = await _http.DeleteAsync($"api/produtos/{id}");
            return response.IsSuccessStatusCode;
        }
    }
}