using Bogus;
using CotiProjetoFinal.Application.DTOs.Fornecedores;
using CotiProjetoFinal.Application.Interfaces;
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
        private readonly IMessageProducer _messageProducer;
        private readonly FornecedorAppService _service;
        private readonly Faker _faker;

        public FornecedorAppServiceTests()
        {
            _fornecedorDomainService = Substitute.For<IFornecedorDomainService>();
            _messageProducer = Substitute.For<IMessageProducer>();
            _service = new FornecedorAppService(_fornecedorDomainService, _messageProducer);
            _faker = new Faker("pt_BR");
        }

        [Fact]
        public async Task CadastrarAsync_DeveAdicionarFornecedorERetornarResponse()
        {
            // Arrange
            var request = new CriarFornecedorRequest
            {
                Nome = _faker.Company.CompanyName()
            };

            // Act
            var response = await _service.CadastrarAsync(request);

            // Assert
            response.Should().NotBeNull();
            response.Id.Should().NotBeEmpty();
            response.Nome.Should().Be(request.Nome.Trim());
            await _fornecedorDomainService.Received(1).CadastrarAsync(
                Arg.Is<Fornecedor>(f => f.Nome == request.Nome.Trim()),
                Arg.Any<CancellationToken>());
            await _messageProducer.Received(1).PublicarFornecedorCadastradoAsync(
                Arg.Is<FornecedorResponse>(f => f.Id == response.Id),
                Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task AtualizarAsync_QuandoFornecedorExiste_DeveAtualizarERetornarResponse()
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
            _fornecedorDomainService.ConsultarPorIdAsync(fornecedor.Id, Arg.Any<CancellationToken>()).Returns(fornecedor);

            // Act
            var response = await _service.AtualizarAsync(request);

            // Assert
            response.Should().BeEquivalentTo(new
            {
                Id = fornecedor.Id,
                Nome = request.Nome.Trim()
            });
            await _fornecedorDomainService.Received(1).AtualizarAsync(
                Arg.Is<Fornecedor>(f => f.Id == fornecedor.Id && f.Nome == request.Nome.Trim()),
                Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task AtualizarAsync_QuandoFornecedorNaoExiste_DeveRetornarNull()
        {
            // Arrange
            var request = new AtualizarFornecedorRequest
            {
                Id = Guid.NewGuid(),
                Nome = _faker.Company.CompanyName()
            };
            _fornecedorDomainService.ConsultarPorIdAsync(request.Id, Arg.Any<CancellationToken>()).Returns((Fornecedor?)null);

            // Act
            var response = await _service.AtualizarAsync(request);

            // Assert
            response.Should().BeNull();
            await _fornecedorDomainService.DidNotReceive().AtualizarAsync(Arg.Any<Fornecedor>(), Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task ExcluirAsync_QuandoFornecedorExisteESemProdutos_DeveRetornarTrue()
        {
            // Arrange
            var fornecedor = new Fornecedor
            {
                Id = Guid.NewGuid(),
                Nome = _faker.Company.CompanyName()
            };
            _fornecedorDomainService.ConsultarPorIdAsync(fornecedor.Id, Arg.Any<CancellationToken>()).Returns(fornecedor);

            // Act
            var resultado = await _service.ExcluirAsync(fornecedor.Id);

            // Assert
            resultado.Should().BeTrue();
            await _fornecedorDomainService.Received(1).ExcluirAsync(fornecedor.Id, Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task ExcluirAsync_QuandoFornecedorNaoExiste_DeveRetornarFalse()
        {
            // Arrange
            var id = Guid.NewGuid();
            _fornecedorDomainService.ConsultarPorIdAsync(id, Arg.Any<CancellationToken>()).Returns((Fornecedor?)null);

            // Act
            var resultado = await _service.ExcluirAsync(id);

            // Assert
            resultado.Should().BeFalse();
            await _fornecedorDomainService.DidNotReceive().ExcluirAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task ExcluirAsync_QuandoFornecedorPossuiProdutos_DevePropagarInvalidOperationException()
        {
            // Arrange
            var fornecedor = new Fornecedor
            {
                Id = Guid.NewGuid(),
                Nome = _faker.Company.CompanyName()
            };
            _fornecedorDomainService.ConsultarPorIdAsync(fornecedor.Id, Arg.Any<CancellationToken>()).Returns(fornecedor);
            _fornecedorDomainService
                .When(s => s.ExcluirAsync(fornecedor.Id, Arg.Any<CancellationToken>()))
                .Do(_ => throw new InvalidOperationException("Não é possível excluir um fornecedor que possui produtos vinculados."));

            // Act
            Func<Task> acao = () => _service.ExcluirAsync(fornecedor.Id);

            // Assert
            await acao.Should().ThrowAsync<InvalidOperationException>()
                .WithMessage("*produtos vinculados*");
        }

        [Fact]
        public async Task ConsultarTodosAsync_DeveRetornarListaDeFornecedores()
        {
            // Arrange
            var fornecedores = new List<Fornecedor>
            {
                new() { Id = Guid.NewGuid(), Nome = _faker.Company.CompanyName() },
                new() { Id = Guid.NewGuid(), Nome = _faker.Company.CompanyName() }
            };
            _fornecedorDomainService.ConsultarTodosAsync(null, null, null, Arg.Any<CancellationToken>()).Returns(fornecedores);

            // Act
            var response = await _service.ConsultarTodosAsync();

            // Assert
            response.Should().HaveCount(2);
            response.Should().BeEquivalentTo(fornecedores.Select(f => new { f.Id, f.Nome }));
        }

        [Fact]
        public async Task ConsultarPorIdAsync_QuandoFornecedorExiste_DeveRetornarFornecedor()
        {
            // Arrange
            var fornecedor = new Fornecedor
            {
                Id = Guid.NewGuid(),
                Nome = _faker.Company.CompanyName()
            };
            _fornecedorDomainService.ConsultarPorIdAsync(fornecedor.Id, Arg.Any<CancellationToken>()).Returns(fornecedor);

            // Act
            var response = await _service.ConsultarPorIdAsync(fornecedor.Id);

            // Assert
            response.Should().BeEquivalentTo(new
            {
                fornecedor.Id,
                fornecedor.Nome
            });
        }

        [Fact]
        public async Task ConsultarPorIdAsync_QuandoFornecedorNaoExiste_DeveRetornarNull()
        {
            // Arrange
            var id = Guid.NewGuid();
            _fornecedorDomainService.ConsultarPorIdAsync(id, Arg.Any<CancellationToken>()).Returns((Fornecedor?)null);

            // Act
            var response = await _service.ConsultarPorIdAsync(id);

            // Assert
            response.Should().BeNull();
        }
    }
}
