using Bogus;
using CotiProjetoFinal.Application.DTOs.Produtos;
using CotiProjetoFinal.Application.Interfaces;
using CotiProjetoFinal.Application.Services;
using CotiProjetoFinal.Domain.Entities;
using CotiProjetoFinal.Domain.Interfaces.Repositories;
using FluentAssertions;
using NSubstitute;

namespace CotiProjetoFinal.Tests.Services
{
    public class ProdutoAppServiceTests
    {
        private readonly IProdutoRepository _produtoRepository;
        private readonly IFornecedorRepository _fornecedorRepository;
        private readonly IMessageProducer _messageProducer;
        private readonly ProdutoAppService _service;
        private readonly Faker _faker;

        public ProdutoAppServiceTests()
        {
            _produtoRepository = Substitute.For<IProdutoRepository>();
            _fornecedorRepository = Substitute.For<IFornecedorRepository>();
            _messageProducer = Substitute.For<IMessageProducer>();
            _service = new ProdutoAppService(_produtoRepository, _fornecedorRepository, _messageProducer);
            _faker = new Faker("pt_BR");
        }

        [Fact]
        public void Cadastrar_ComFornecedorValido_DeveSalvarEPublicarNaFila()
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
            _fornecedorRepository.ObterPorId(fornecedor.Id).Returns(fornecedor);

            // Act
            var response = _service.Cadastrar(request);

            // Assert
            response.Should().NotBeNull();
            response.Id.Should().NotBeEmpty();
            response.NomeFornecedor.Should().Be(fornecedor.Nome);
            _produtoRepository.Received(1).Adicionar(Arg.Is<Produto>(p => p.FornecedorId == fornecedor.Id));
            _messageProducer.Received(1).PublicarProdutoCadastrado(Arg.Is<ProdutoResponse>(p => p.Id == response.Id));
        }

        [Fact]
        public void Cadastrar_ComFornecedorInexistente_DeveLancarKeyNotFoundException()
        {
            // Arrange
            var request = new CriarProdutoRequest
            {
                Nome = _faker.Commerce.ProductName(),
                Preco = 99.90m,
                Quantidade = 5,
                FornecedorId = Guid.NewGuid()
            };
            _fornecedorRepository.ObterPorId(request.FornecedorId).Returns((Fornecedor?)null);

            // Act
            Action acao = () => _service.Cadastrar(request);

            // Assert
            acao.Should().Throw<KeyNotFoundException>()
                .WithMessage("*Fornecedor*");
            _produtoRepository.DidNotReceive().Adicionar(Arg.Any<Produto>());
            _messageProducer.DidNotReceive().PublicarProdutoCadastrado(Arg.Any<ProdutoResponse>());
        }

        [Fact]
        public void Excluir_QuandoProdutoNaoExiste_DeveRetornarFalse()
        {
            // Arrange
            var id = Guid.NewGuid();
            _produtoRepository.ObterPorId(id).Returns((Produto?)null);

            // Act
            var resultado = _service.Excluir(id);

            // Assert
            resultado.Should().BeFalse();
            _produtoRepository.DidNotReceive().Excluir(Arg.Any<Produto>());
        }
    }
}