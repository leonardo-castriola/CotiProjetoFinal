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
            _fornecedorDomainService.ConsultarPorId(fornecedor.Id).Returns(fornecedor);

            // Act
            var response = await _service.CadastrarAsync(request);

            // Assert
            response.Should().NotBeNull();
            response.Id.Should().NotBeEmpty();
            response.NomeFornecedor.Should().Be(fornecedor.Nome);
            _produtoDomainService.Received(1).Cadastrar(Arg.Is<Produto>(p => p.FornecedorId == fornecedor.Id));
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
            _fornecedorDomainService.ConsultarPorId(request.FornecedorId).Returns((Fornecedor?)null);

            // Act
            Func<Task> acao = () => _service.CadastrarAsync(request);

            // Assert
            await acao.Should().ThrowAsync<KeyNotFoundException>()
                .WithMessage("*Fornecedor*");
            _produtoDomainService.DidNotReceive().Cadastrar(Arg.Any<Produto>());
            await _messageProducer.DidNotReceive().PublicarProdutoCadastradoAsync(
                Arg.Any<ProdutoResponse>(),
                Arg.Any<CancellationToken>());
        }

        [Fact]
        public void Atualizar_QuandoProdutoEFornecedorExistem_DeveAtualizarERetornarResponse()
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
            _produtoDomainService.ConsultarPorId(produto.Id).Returns(produto);
            _fornecedorDomainService.ConsultarPorId(fornecedor.Id).Returns(fornecedor);

            // Act
            var response = _service.Atualizar(request);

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
            _produtoDomainService.Received(1).Atualizar(Arg.Is<Produto>(p =>
                p.Id == produto.Id &&
                p.Nome == request.Nome.Trim() &&
                p.Preco == request.Preco &&
                p.Quantidade == request.Quantidade));
        }

        [Fact]
        public void Atualizar_QuandoProdutoNaoExiste_DeveRetornarNull()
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
            _produtoDomainService.ConsultarPorId(request.Id).Returns((Produto?)null);

            // Act
            var response = _service.Atualizar(request);

            // Assert
            response.Should().BeNull();
            _produtoDomainService.DidNotReceive().Atualizar(Arg.Any<Produto>());
        }

        [Fact]
        public void Atualizar_QuandoFornecedorNaoExiste_DeveLancarKeyNotFoundException()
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
            _produtoDomainService.ConsultarPorId(produto.Id).Returns(produto);
            _fornecedorDomainService.ConsultarPorId(request.FornecedorId).Returns((Fornecedor?)null);

            // Act
            Action acao = () => _service.Atualizar(request);

            // Assert
            acao.Should().Throw<KeyNotFoundException>()
                .WithMessage("*Fornecedor*");
            _produtoDomainService.DidNotReceive().Atualizar(Arg.Any<Produto>());
        }

        [Fact]
        public void Excluir_QuandoProdutoExiste_DeveRetornarTrue()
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
            _produtoDomainService.ConsultarPorId(produto.Id).Returns(produto);

            // Act
            var resultado = _service.Excluir(produto.Id);

            // Assert
            resultado.Should().BeTrue();
            _produtoDomainService.Received(1).Excluir(produto.Id);
        }

        [Fact]
        public void Excluir_QuandoProdutoNaoExiste_DeveRetornarFalse()
        {
            // Arrange
            var id = Guid.NewGuid();
            _produtoDomainService.ConsultarPorId(id).Returns((Produto?)null);

            // Act
            var resultado = _service.Excluir(id);

            // Assert
            resultado.Should().BeFalse();
            _produtoDomainService.DidNotReceive().Excluir(Arg.Any<Guid>());
        }

        [Fact]
        public void ConsultarTodos_DeveRetornarListaDeProdutosComFornecedor()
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
            _produtoDomainService.ConsultarTodos().Returns(produtos);

            // Act
            var response = _service.ConsultarTodos();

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
        public void ConsultarPorId_QuandoProdutoExiste_DeveRetornarProduto()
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
            _produtoDomainService.ConsultarPorId(produto.Id).Returns(produto);

            // Act
            var response = _service.ConsultarPorId(produto.Id);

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
        public void ConsultarPorId_QuandoProdutoNaoExiste_DeveRetornarNull()
        {
            // Arrange
            var id = Guid.NewGuid();
            _produtoDomainService.ConsultarPorId(id).Returns((Produto?)null);

            // Act
            var response = _service.ConsultarPorId(id);

            // Assert
            response.Should().BeNull();
        }
    }
}
