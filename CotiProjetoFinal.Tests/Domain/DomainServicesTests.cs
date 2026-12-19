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
        public void FornecedorDomainService_Cadastrar_ComNomeVazio_DeveLancarArgumentException()
        {
            // Arrange
            var fornecedor = new Fornecedor { Id = Guid.NewGuid(), Nome = "   " };

            // Act
            Action acao = () => _fornecedorDomainService.Cadastrar(fornecedor);

            // Assert
            acao.Should().Throw<ArgumentException>()
                .WithMessage("*nome*");
            _fornecedorRepository.DidNotReceive().Adicionar(Arg.Any<Fornecedor>());
        }

        [Fact]
        public void FornecedorDomainService_Excluir_ComProdutosVinculados_DeveLancarInvalidOperationException()
        {
            // Arrange
            var fornecedor = new Fornecedor { Id = Guid.NewGuid(), Nome = _faker.Company.CompanyName() };
            _fornecedorRepository.ObterPorId(fornecedor.Id).Returns(fornecedor);
            _fornecedorRepository.PossuiProdutos(fornecedor.Id).Returns(true);

            // Act
            Action acao = () => _fornecedorDomainService.Excluir(fornecedor.Id);

            // Assert
            acao.Should().Throw<InvalidOperationException>()
                .WithMessage("*produtos vinculados*");
            _fornecedorRepository.DidNotReceive().Excluir(Arg.Any<Fornecedor>());
        }

        [Fact]
        public void ProdutoDomainService_Cadastrar_ComPrecoInvalido_DeveLancarArgumentOutOfRangeException()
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
            Action acao = () => _produtoDomainService.Cadastrar(produto);

            // Assert
            acao.Should().Throw<ArgumentOutOfRangeException>()
                .WithMessage("*preço*");
            _produtoRepository.DidNotReceive().Adicionar(Arg.Any<Produto>());
        }

        [Fact]
        public void ProdutoDomainService_Cadastrar_ComFornecedorValido_DeveAdicionarProduto()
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
            _fornecedorRepository.ObterPorId(fornecedor.Id).Returns(fornecedor);

            // Act
            _produtoDomainService.Cadastrar(produto);

            // Assert
            produto.Nome.Should().Be(produto.Nome.Trim());
            produto.Fornecedor.Should().BeSameAs(fornecedor);
            _produtoRepository.Received(1).Adicionar(produto);
        }
    }
}
