using Bogus;
using CotiProjetoFinal.Application.DTOs.Fornecedores;
using CotiProjetoFinal.Application.Services;
using CotiProjetoFinal.Domain.Entities;
using CotiProjetoFinal.Domain.Interfaces.Services;
using FluentAssertions;
using NSubstitute;

namespace CotiProjetoFinal.Tests.Services
{
    public class FornecedorAppServiceTests
    {
        private readonly IFornecedorDomainService _fornecedorDomainService;
        private readonly FornecedorAppService _service;
        private readonly Faker _faker;

        public FornecedorAppServiceTests()
        {
            _fornecedorDomainService = Substitute.For<IFornecedorDomainService>();
            _service = new FornecedorAppService(_fornecedorDomainService);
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
            _fornecedorDomainService.Received(1).Cadastrar(Arg.Is<Fornecedor>(f => f.Nome == request.Nome.Trim()));
        }

        [Fact]
        public void Atualizar_QuandoFornecedorExiste_DeveAtualizarERetornarResponse()
        {
            // Arrange
            var fornecedor = new Fornecedor
            {
                Id = Guid.NewGuid(),
                Nome = _faker.Company.CompanyName()
            };
            var request = new AtualizarFornecedorRequest
            {
                Id = fornecedor.Id,
                Nome = $"  {_faker.Company.CompanyName()}  "
            };
            _fornecedorDomainService.ConsultarPorId(fornecedor.Id).Returns(fornecedor);

            // Act
            var response = _service.Atualizar(request);

            // Assert
            response.Should().BeEquivalentTo(new
            {
                Id = fornecedor.Id,
                Nome = request.Nome.Trim()
            });
            _fornecedorDomainService.Received(1).Atualizar(Arg.Is<Fornecedor>(f => f.Id == fornecedor.Id && f.Nome == request.Nome.Trim()));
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
            _fornecedorDomainService.ConsultarPorId(request.Id).Returns((Fornecedor?)null);

            // Act
            var response = _service.Atualizar(request);

            // Assert
            response.Should().BeNull();
            _fornecedorDomainService.DidNotReceive().Atualizar(Arg.Any<Fornecedor>());
        }

        [Fact]
        public void Excluir_QuandoFornecedorExisteESemProdutos_DeveRetornarTrue()
        {
            // Arrange
            var fornecedor = new Fornecedor
            {
                Id = Guid.NewGuid(),
                Nome = _faker.Company.CompanyName()
            };
            _fornecedorDomainService.ConsultarPorId(fornecedor.Id).Returns(fornecedor);

            // Act
            var resultado = _service.Excluir(fornecedor.Id);

            // Assert
            resultado.Should().BeTrue();
            _fornecedorDomainService.Received(1).Excluir(fornecedor.Id);
        }

        [Fact]
        public void Excluir_QuandoFornecedorNaoExiste_DeveRetornarFalse()
        {
            // Arrange
            var id = Guid.NewGuid();
            _fornecedorDomainService.ConsultarPorId(id).Returns((Fornecedor?)null);

            // Act
            var resultado = _service.Excluir(id);

            // Assert
            resultado.Should().BeFalse();
            _fornecedorDomainService.DidNotReceive().Excluir(Arg.Any<Guid>());
        }

        [Fact]
        public void Excluir_QuandoFornecedorPossuiProdutos_DevePropagarInvalidOperationException()
        {
            // Arrange
            var fornecedor = new Fornecedor
            {
                Id = Guid.NewGuid(),
                Nome = _faker.Company.CompanyName()
            };
            _fornecedorDomainService.ConsultarPorId(fornecedor.Id).Returns(fornecedor);
            _fornecedorDomainService
                .When(s => s.Excluir(fornecedor.Id))
                .Do(_ => throw new InvalidOperationException("Não é possível excluir um fornecedor que possui produtos vinculados."));

            // Act
            Action acao = () => _service.Excluir(fornecedor.Id);

            // Assert
            acao.Should().Throw<InvalidOperationException>()
                .WithMessage("*produtos vinculados*");
        }

        [Fact]
        public void ConsultarTodos_DeveRetornarListaDeFornecedores()
        {
            // Arrange
            var fornecedores = new List<Fornecedor>
            {
                new() { Id = Guid.NewGuid(), Nome = _faker.Company.CompanyName() },
                new() { Id = Guid.NewGuid(), Nome = _faker.Company.CompanyName() }
            };
            _fornecedorDomainService.ConsultarTodos().Returns(fornecedores);

            // Act
            var response = _service.ConsultarTodos();

            // Assert
            response.Should().HaveCount(2);
            response.Should().BeEquivalentTo(fornecedores.Select(f => new { f.Id, f.Nome }));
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
            _fornecedorDomainService.ConsultarPorId(fornecedor.Id).Returns(fornecedor);

            // Act
            var response = _service.ConsultarPorId(fornecedor.Id);

            // Assert
            response.Should().BeEquivalentTo(new
            {
                fornecedor.Id,
                fornecedor.Nome
            });
        }

        [Fact]
        public void ConsultarPorId_QuandoFornecedorNaoExiste_DeveRetornarNull()
        {
            // Arrange
            var id = Guid.NewGuid();
            _fornecedorDomainService.ConsultarPorId(id).Returns((Fornecedor?)null);

            // Act
            var response = _service.ConsultarPorId(id);

            // Assert
            response.Should().BeNull();
        }
    }
}
