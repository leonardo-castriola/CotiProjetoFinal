using Bogus;
using CotiProjetoFinal.Domain.Entities;
using CotiProjetoFinal.Domain.Interfaces.Repositories;
using CotiProjetoFinal.Domain.Services;
using FluentAssertions;
using NSubstitute;

namespace CotiProjetoFinal.Tests.Domain
{
    public class DomainServicesTests
    {
        private readonly IFornecedorRepository _fornecedorRepository;
        private readonly IProdutoRepository _produtoRepository;
        private readonly FornecedorDomainService _fornecedorDomainService;
        private readonly ProdutoDomainService _produtoDomainService;
        private readonly Faker _faker;

        public DomainServicesTests()
        {
            _fornecedorRepository = Substitute.For<IFornecedorRepository>();
            _produtoRepository = Substitute.For<IProdutoRepository>();
            _fornecedorDomainService = new FornecedorDomainService(_fornecedorRepository);
            _produtoDomainService = new ProdutoDomainService(_produtoRepository, _fornecedorRepository);
            _faker = new Faker("pt_BR");
        }

        [Fact]
        public async Task FornecedorDomainService_CadastrarAsync_ComNomeVazio_DeveLancarArgumentException()
        {
            // Arrange
            var fornecedor = new Fornecedor { Id = Guid.NewGuid(), Nome = "   " };

            // Act
            Func<Task> acao = () => _fornecedorDomainService.CadastrarAsync(fornecedor);

            // Assert
            await acao.Should().ThrowAsync<ArgumentException>()
                .WithMessage("*nome*");
            await _fornecedorRepository.DidNotReceive().AdicionarAsync(Arg.Any<Fornecedor>(), Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task FornecedorDomainService_ExcluirAsync_ComProdutosVinculados_DeveLancarInvalidOperationException()
        {
            // Arrange
            var fornecedor = new Fornecedor { Id = Guid.NewGuid(), Nome = _faker.Company.CompanyName() };
            _fornecedorRepository.ObterPorIdAsync(fornecedor.Id, Arg.Any<CancellationToken>()).Returns(fornecedor);
            _fornecedorRepository.PossuiProdutosAsync(fornecedor.Id, Arg.Any<CancellationToken>()).Returns(true);

            // Act
            Func<Task> acao = () => _fornecedorDomainService.ExcluirAsync(fornecedor.Id);

            // Assert
            await acao.Should().ThrowAsync<InvalidOperationException>()
                .WithMessage("*produtos vinculados*");
            await _fornecedorRepository.DidNotReceive().ExcluirAsync(Arg.Any<Fornecedor>(), Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task ProdutoDomainService_CadastrarAsync_ComPrecoInvalido_DeveLancarArgumentOutOfRangeException()
        {
            // Arrange
            var produto = new Produto
            {
                Id = Guid.NewGuid(),
                Nome = _faker.Commerce.ProductName(),
                Preco = 0m,
                Quantidade = 5,
                FornecedorId = Guid.NewGuid()
            };

            // Act
            Func<Task> acao = () => _produtoDomainService.CadastrarAsync(produto);

            // Assert
            await acao.Should().ThrowAsync<ArgumentOutOfRangeException>()
                .WithMessage("*preço*");
            await _produtoRepository.DidNotReceive().AdicionarAsync(Arg.Any<Produto>(), Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task ProdutoDomainService_CadastrarAsync_ComFornecedorValido_DeveAdicionarProduto()
        {
            // Arrange
            var fornecedor = new Fornecedor { Id = Guid.NewGuid(), Nome = _faker.Company.CompanyName() };
            var produto = new Produto
            {
                Id = Guid.NewGuid(),
                Nome = $"  {_faker.Commerce.ProductName()}  ",
                Preco = 99.90m,
                Quantidade = 10,
                FornecedorId = fornecedor.Id
            };
            _fornecedorRepository.ObterPorIdAsync(fornecedor.Id, Arg.Any<CancellationToken>()).Returns(fornecedor);

            // Act
            await _produtoDomainService.CadastrarAsync(produto);

            // Assert
            produto.Nome.Should().Be(produto.Nome.Trim());
            produto.Fornecedor.Should().BeSameAs(fornecedor);
            await _produtoRepository.Received(1).AdicionarAsync(produto, Arg.Any<CancellationToken>());
        }
    }
}
