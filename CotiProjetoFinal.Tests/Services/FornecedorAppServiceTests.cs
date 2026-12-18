using Bogus;
using CotiProjetoFinal.Application.DTOs.Fornecedores;
using CotiProjetoFinal.Application.Services;
using CotiProjetoFinal.Domain.Entities;
using CotiProjetoFinal.Domain.Interfaces.Repositories;
using FluentAssertions;
using NSubstitute;

namespace CotiProjetoFinal.Tests.Services
{
    public class FornecedorAppServiceTests
    {
        private readonly IFornecedorRepository _fornecedorRepository;
        private readonly FornecedorAppService _service;
        private readonly Faker _faker;

        public FornecedorAppServiceTests()
        {
            _fornecedorRepository = Substitute.For<IFornecedorRepository>();
            _service = new FornecedorAppService(_fornecedorRepository);
            _faker = new Faker("pt_BR");
        }

        [Fact]
        public void Cadastrar_DeveAdicionarFornecedorERetornarResponse()
        {
            // Arrange
            var request = new CriarFornecedorRequest
            {
                Nome = _faker.Company.CompanyName()
            };

            // Act
            var response = _service.Cadastrar(request);

            // Assert
            response.Should().NotBeNull();
            response.Id.Should().NotBeEmpty();
            response.Nome.Should().Be(request.Nome.Trim());
            _fornecedorRepository.Received(1).Adicionar(Arg.Is<Fornecedor>(f => f.Nome == request.Nome.Trim()));
        }

        [Fact]
        public void Atualizar_QuandoFornecedorNaoExiste_DeveRetornarNull()
        {
            // Arrange
            var request = new AtualizarFornecedorRequest
            {
                Id = Guid.NewGuid(),
                Nome = _faker.Company.CompanyName()
            };
            _fornecedorRepository.ObterPorId(request.Id).Returns((Fornecedor?)null);

            // Act
            var response = _service.Atualizar(request);

            // Assert
            response.Should().BeNull();
            _fornecedorRepository.DidNotReceive().Atualizar(Arg.Any<Fornecedor>());
        }

        [Fact]
        public void Excluir_QuandoFornecedorExiste_DeveRetornarTrue()
        {
            // Arrange
            var fornecedor = new Fornecedor
            {
                Id = Guid.NewGuid(),
                Nome = _faker.Company.CompanyName()
            };
            _fornecedorRepository.ObterPorId(fornecedor.Id).Returns(fornecedor);

            // Act
            var resultado = _service.Excluir(fornecedor.Id);

            // Assert
            resultado.Should().BeTrue();
            _fornecedorRepository.Received(1).Excluir(fornecedor);
        }

        [Fact]
        public void ConsultarPorId_QuandoFornecedorExiste_DeveRetornarFornecedor()
        {
            // Arrange
            var fornecedor = new Fornecedor
            {
                Id = Guid.NewGuid(),
                Nome = _faker.Company.CompanyName()
            };
            _fornecedorRepository.ObterPorId(fornecedor.Id).Returns(fornecedor);

            // Act
            var response = _service.ConsultarPorId(fornecedor.Id);

            // Assert
            response.Should().NotBeNull();
            response!.Id.Should().Be(fornecedor.Id);
            response.Nome.Should().Be(fornecedor.Nome);
        }
    }
}