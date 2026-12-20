using Bogus;
using CotiProjetoFinal.Application.DTOs.Produtos;
using CotiProjetoFinal.Application.Interfaces;
using CotiProjetoFinal.Application.Services;
using CotiProjetoFinal.Domain.Entities;
using CotiProjetoFinal.Domain.Interfaces.Services;
using FluentAssertions;
using NSubstitute;

namespace CotiProjetoFinal.Tests.Services
{
    public class ProdutoAppServiceTests
    {
        private readonly IProdutoDomainService _produtoDomainService;
        private readonly IFornecedorDomainService _fornecedorDomainService;
        private readonly IMessageProducer _messageProducer;
        private readonly ProdutoAppService _service;
        private readonly Faker _faker;

        public ProdutoAppServiceTests()
        {
            _produtoDomainService = Substitute.For<IProdutoDomainService>();
            _fornecedorDomainService = Substitute.For<IFornecedorDomainService>();
            _messageProducer = Substitute.For<IMessageProducer>();
            _service = new ProdutoAppService(_produtoDomainService, _fornecedorDomainService, _messageProducer);
            _faker = new Faker("pt_BR");
        }

        [Fact]
        public async Task CadastrarAsync_ComFornecedorValido_DeveSalvarEPublicarNaFila()
        {
            // Arrange
            var fornecedor = new Fornecedor
            {
                Id = Guid.NewGuid(),
                Nome = _faker.Company.CompanyName()
            };
            var request = new CriarProdutoRequest
            {
                Nome = _faker.Commerce.ProductName(),
                Preco = _faker.Random.Decimal(10, 500),
                Quantidade = _faker.Random.Int(1, 50),
                FornecedorId = fornecedor.Id
            };
            _fornecedorDomainService.ConsultarPorIdAsync(fornecedor.Id, Arg.Any<CancellationToken>()).Returns(fornecedor);

            // Act
            var response = await _service.CadastrarAsync(request);

            // Assert
            response.Should().NotBeNull();
            response.Id.Should().NotBeEmpty();
            response.NomeFornecedor.Should().Be(fornecedor.Nome);
            await _produtoDomainService.Received(1).CadastrarAsync(
                Arg.Is<Produto>(p => p.FornecedorId == fornecedor.Id),
                Arg.Any<CancellationToken>());
            await _messageProducer.Received(1).PublicarProdutoCadastradoAsync(
                Arg.Is<ProdutoResponse>(p => p.Id == response.Id),
                Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task CadastrarAsync_ComFornecedorInexistente_DeveLancarKeyNotFoundException()
        {
            // Arrange
            var request = new CriarProdutoRequest
            {
                Nome = _faker.Commerce.ProductName(),
                Preco = 99.90m,
                Quantidade = 5,
                FornecedorId = Guid.NewGuid()
            };
            _fornecedorDomainService.ConsultarPorIdAsync(request.FornecedorId, Arg.Any<CancellationToken>()).Returns((Fornecedor?)null);

            // Act
            Func<Task> acao = () => _service.CadastrarAsync(request);

            // Assert
            await acao.Should().ThrowAsync<KeyNotFoundException>()
                .WithMessage("*Fornecedor*");
            await _produtoDomainService.DidNotReceive().CadastrarAsync(Arg.Any<Produto>(), Arg.Any<CancellationToken>());
            await _messageProducer.DidNotReceive().PublicarProdutoCadastradoAsync(
                Arg.Any<ProdutoResponse>(),
                Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task AtualizarAsync_QuandoProdutoEFornecedorExistem_DeveAtualizarERetornarResponse()
        {
            // Arrange
            var fornecedor = new Fornecedor
            {
                Id = Guid.NewGuid(),
                Nome = _faker.Company.CompanyName()
            };
            var produto = new Produto
            {
                Id = Guid.NewGuid(),
                Nome = _faker.Commerce.ProductName(),
                Preco = 50m,
                Quantidade = 2,
                FornecedorId = fornecedor.Id
            };
            var request = new AtualizarProdutoRequest
            {
                Id = produto.Id,
                Nome = $"  {_faker.Commerce.ProductName()}  ",
                Preco = 199.90m,
                Quantidade = 10,
                FornecedorId = fornecedor.Id
            };
            _produtoDomainService.ConsultarPorIdAsync(produto.Id, Arg.Any<CancellationToken>()).Returns(produto);
            _fornecedorDomainService.ConsultarPorIdAsync(fornecedor.Id, Arg.Any<CancellationToken>()).Returns(fornecedor);

            // Act
            var response = await _service.AtualizarAsync(request);

            // Assert
            response.Should().BeEquivalentTo(new
            {
                Id = produto.Id,
                Nome = request.Nome.Trim(),
                request.Preco,
                request.Quantidade,
                request.FornecedorId,
                NomeFornecedor = fornecedor.Nome
            });
            await _produtoDomainService.Received(1).AtualizarAsync(
                Arg.Is<Produto>(p =>
                    p.Id == produto.Id &&
                    p.Nome == request.Nome.Trim() &&
                    p.Preco == request.Preco &&
                    p.Quantidade == request.Quantidade),
                Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task AtualizarAsync_QuandoProdutoNaoExiste_DeveRetornarNull()
        {
            // Arrange
            var request = new AtualizarProdutoRequest
            {
                Id = Guid.NewGuid(),
                Nome = _faker.Commerce.ProductName(),
                Preco = 100m,
                Quantidade = 3,
                FornecedorId = Guid.NewGuid()
            };
            _produtoDomainService.ConsultarPorIdAsync(request.Id, Arg.Any<CancellationToken>()).Returns((Produto?)null);

            // Act
            var response = await _service.AtualizarAsync(request);

            // Assert
            response.Should().BeNull();
            await _produtoDomainService.DidNotReceive().AtualizarAsync(Arg.Any<Produto>(), Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task AtualizarAsync_QuandoFornecedorNaoExiste_DeveLancarKeyNotFoundException()
        {
            // Arrange
            var produto = new Produto
            {
                Id = Guid.NewGuid(),
                Nome = _faker.Commerce.ProductName(),
                Preco = 50m,
                Quantidade = 2,
                FornecedorId = Guid.NewGuid()
            };
            var request = new AtualizarProdutoRequest
            {
                Id = produto.Id,
                Nome = _faker.Commerce.ProductName(),
                Preco = 80m,
                Quantidade = 4,
                FornecedorId = Guid.NewGuid()
            };
            _produtoDomainService.ConsultarPorIdAsync(produto.Id, Arg.Any<CancellationToken>()).Returns(produto);
            _fornecedorDomainService.ConsultarPorIdAsync(request.FornecedorId, Arg.Any<CancellationToken>()).Returns((Fornecedor?)null);

            // Act
            Func<Task> acao = () => _service.AtualizarAsync(request);

            // Assert
            await acao.Should().ThrowAsync<KeyNotFoundException>()
                .WithMessage("*Fornecedor*");
            await _produtoDomainService.DidNotReceive().AtualizarAsync(Arg.Any<Produto>(), Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task ExcluirAsync_QuandoProdutoExiste_DeveRetornarTrue()
        {
            // Arrange
            var produto = new Produto
            {
                Id = Guid.NewGuid(),
                Nome = _faker.Commerce.ProductName(),
                Preco = 45m,
                Quantidade = 1,
                FornecedorId = Guid.NewGuid()
            };
            _produtoDomainService.ConsultarPorIdAsync(produto.Id, Arg.Any<CancellationToken>()).Returns(produto);

            // Act
            var resultado = await _service.ExcluirAsync(produto.Id);

            // Assert
            resultado.Should().BeTrue();
            await _produtoDomainService.Received(1).ExcluirAsync(produto.Id, Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task ExcluirAsync_QuandoProdutoNaoExiste_DeveRetornarFalse()
        {
            // Arrange
            var id = Guid.NewGuid();
            _produtoDomainService.ConsultarPorIdAsync(id, Arg.Any<CancellationToken>()).Returns((Produto?)null);

            // Act
            var resultado = await _service.ExcluirAsync(id);

            // Assert
            resultado.Should().BeFalse();
            await _produtoDomainService.DidNotReceive().ExcluirAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task ConsultarTodosAsync_DeveRetornarListaDeProdutosComFornecedor()
        {
            // Arrange
            var fornecedor = new Fornecedor { Id = Guid.NewGuid(), Nome = _faker.Company.CompanyName() };
            var produtos = new List<Produto>
            {
                new()
                {
                    Id = Guid.NewGuid(),
                    Nome = _faker.Commerce.ProductName(),
                    Preco = 120m,
                    Quantidade = 5,
                    FornecedorId = fornecedor.Id,
                    Fornecedor = fornecedor
                },
                new()
                {
                    Id = Guid.NewGuid(),
                    Nome = _faker.Commerce.ProductName(),
                    Preco = 250m,
                    Quantidade = 8,
                    FornecedorId = fornecedor.Id,
                    Fornecedor = fornecedor
                }
            };
            _produtoDomainService.ConsultarTodosAsync(null, null, null, Arg.Any<CancellationToken>()).Returns(produtos);

            // Act
            var response = await _service.ConsultarTodosAsync();

            // Assert
            response.Should().HaveCount(2);
            response.Should().BeEquivalentTo(produtos.Select(p => new
            {
                p.Id,
                p.Nome,
                p.Preco,
                p.Quantidade,
                p.FornecedorId,
                NomeFornecedor = p.Fornecedor!.Nome
            }));
        }

        [Fact]
        public async Task ConsultarPorIdAsync_QuandoProdutoExiste_DeveRetornarProduto()
        {
            // Arrange
            var fornecedor = new Fornecedor { Id = Guid.NewGuid(), Nome = _faker.Company.CompanyName() };
            var produto = new Produto
            {
                Id = Guid.NewGuid(),
                Nome = _faker.Commerce.ProductName(),
                Preco = 75.50m,
                Quantidade = 12,
                FornecedorId = fornecedor.Id,
                Fornecedor = fornecedor
            };
            _produtoDomainService.ConsultarPorIdAsync(produto.Id, Arg.Any<CancellationToken>()).Returns(produto);

            // Act
            var response = await _service.ConsultarPorIdAsync(produto.Id);

            // Assert
            response.Should().BeEquivalentTo(new
            {
                produto.Id,
                produto.Nome,
                produto.Preco,
                produto.Quantidade,
                produto.FornecedorId,
                NomeFornecedor = fornecedor.Nome
            });
        }

        [Fact]
        public async Task ConsultarPorIdAsync_QuandoProdutoNaoExiste_DeveRetornarNull()
        {
            // Arrange
            var id = Guid.NewGuid();
            _produtoDomainService.ConsultarPorIdAsync(id, Arg.Any<CancellationToken>()).Returns((Produto?)null);

            // Act
            var response = await _service.ConsultarPorIdAsync(id);

            // Assert
            response.Should().BeNull();
        }
    }
}
