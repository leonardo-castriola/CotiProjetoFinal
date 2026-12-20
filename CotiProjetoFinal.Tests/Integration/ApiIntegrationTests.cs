using System.Net;
using System.Net.Http.Json;
using CotiProjetoFinal.Application.DTOs.Fornecedores;
using CotiProjetoFinal.Application.DTOs.Logs;
using CotiProjetoFinal.Application.DTOs.Produtos;
using CotiProjetoFinal.Domain.Entities;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using NSubstitute;

namespace CotiProjetoFinal.Tests.Integration
{
    public class ApiIntegrationTests : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly CustomWebApplicationFactory _factory;
        private readonly HttpClient _client;

        public ApiIntegrationTests(CustomWebApplicationFactory factory)
        {
            _factory = factory;
            _client = factory.CreateClient();
        }

        [Fact]
        public async Task PostFornecedor_ComDadosValidos_DeveRetornar201Created()
        {
            // Arrange
            var request = new CriarFornecedorRequest { Nome = "Fornecedor Integração Ltda" };

            // Act
            var response = await _client.PostAsJsonAsync("/api/fornecedores", request);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.Created);
            var body = await response.Content.ReadFromJsonAsync<FornecedorResponse>();
            body.Should().NotBeNull();
            body!.Id.Should().NotBeEmpty();
            body.Nome.Should().Be("Fornecedor Integração Ltda");
        }

        [Fact]
        public async Task PostFornecedor_ComNomeVazio_DeveRetornar400BadRequest()
        {
            // Arrange
            var request = new CriarFornecedorRequest { Nome = "" };

            // Act
            var response = await _client.PostAsJsonAsync("/api/fornecedores", request);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        }

        [Fact]
        public async Task GetFornecedorPorId_QuandoNaoExiste_DeveRetornar404NotFound()
        {
            // Arrange
            var id = Guid.NewGuid();
            _factory.FornecedorRepositoryMock.ObterPorIdAsync(id, Arg.Any<CancellationToken>()).Returns((Fornecedor?)null);

            // Act
            var response = await _client.GetAsync($"/api/fornecedores/{id}");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        }

        [Fact]
        public async Task DeleteFornecedor_ComProdutosVinculados_DeveRetornar409ConflictComProblemDetails()
        {
            // Arrange
            var fornecedor = new Fornecedor { Id = Guid.NewGuid(), Nome = "Fornecedor Com Produtos" };
            _factory.FornecedorRepositoryMock.ObterPorIdAsync(fornecedor.Id, Arg.Any<CancellationToken>()).Returns(fornecedor);
            _factory.FornecedorRepositoryMock.PossuiProdutosAsync(fornecedor.Id, Arg.Any<CancellationToken>()).Returns(true);

            // Act
            var response = await _client.DeleteAsync($"/api/fornecedores/{fornecedor.Id}");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.Conflict);
            var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>();
            problem.Should().NotBeNull();
            problem!.Status.Should().Be(409);
            problem.Detail.Should().Contain("produtos vinculados");
        }

        [Fact]
        public async Task PostProduto_ComFornecedorInexistente_DeveRetornar404ComProblemDetails()
        {
            // Arrange
            var fornecedorId = Guid.NewGuid();
            _factory.FornecedorRepositoryMock.ObterPorIdAsync(fornecedorId, Arg.Any<CancellationToken>()).Returns((Fornecedor?)null);

            var request = new CriarProdutoRequest
            {
                Nome = "Teclado Teste",
                Preco = 150m,
                Quantidade = 5,
                FornecedorId = fornecedorId
            };

            // Act
            var response = await _client.PostAsJsonAsync("/api/produtos", request);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.NotFound);
            var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>();
            problem.Should().NotBeNull();
            problem!.Status.Should().Be(404);
            problem.Detail.Should().Contain("Fornecedor");
        }

        [Fact]
        public async Task GetProdutos_ComFiltrosDePaginacao_DeveRepassarParametrosERetornar200()
        {
            // Arrange
            var fornecedor = new Fornecedor { Id = Guid.NewGuid(), Nome = "Tech" };
            var produtos = new List<Produto>
            {
                new() { Id = Guid.NewGuid(), Nome = "Mouse Pro", Preco = 120m, Quantidade = 10, FornecedorId = fornecedor.Id, Fornecedor = fornecedor }
            };
            _factory.ProdutoRepositoryMock.ObterTodosAsync("Mouse", 1, 10, Arg.Any<CancellationToken>()).Returns(produtos);

            // Act
            var response = await _client.GetAsync("/api/produtos?busca=Mouse&pagina=1&tamanho=10");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);
            var lista = await response.Content.ReadFromJsonAsync<List<ProdutoResponse>>();
            lista.Should().ContainSingle().Which.Nome.Should().Be("Mouse Pro");
        }

        [Fact]
        public async Task GetLogs_DeveRetornar200ComListaDeLogsDoMongoDB()
        {
            // Arrange
            var logs = new List<EmailLogResponse>
            {
                new()
                {
                    Id = "676500000000000000000001",
                    ProdutoId = Guid.NewGuid(),
                    NomeProduto = "Monitor 27\"",
                    Destinatario = "sergio.coti@gmail.com",
                    Assunto = "Novo produto cadastrado: Monitor 27\"",
                    Corpo = "Produto: Monitor 27\" | Preço: R$ 999,00",
                    DataEnvioUtc = DateTime.UtcNow
                }
            };
            _factory.EmailLogRepositoryMock.ConsultarRecentesAsync(20, Arg.Any<CancellationToken>()).Returns(logs);

            // Act
            var response = await _client.GetAsync("/api/logs?limite=20");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);
            var resultado = await response.Content.ReadFromJsonAsync<List<EmailLogResponse>>();
            resultado.Should().ContainSingle().Which.Destinatario.Should().Be("sergio.coti@gmail.com");
        }
    }
}
