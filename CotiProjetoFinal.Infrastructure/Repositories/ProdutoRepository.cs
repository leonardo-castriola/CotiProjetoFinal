using CotiProjetoFinal.Domain.Entities;
using CotiProjetoFinal.Domain.Interfaces.Repositories;
using CotiProjetoFinal.Infrastructure.Contexts;
using Microsoft.EntityFrameworkCore;

namespace CotiProjetoFinal.Infrastructure.Repositories
{
    public class ProdutoRepository : IProdutoRepository
    {
        private readonly DataContext _context;

        public ProdutoRepository(DataContext context)
        {
            _context = context;
        }

        public void Adicionar(Produto produto)
        {
            _context.Produtos.Add(produto);
            _context.SaveChanges();
        }

        public void Atualizar(Produto produto)
        {
            _context.Produtos.Update(produto);
            _context.SaveChanges();
        }

        public void Excluir(Produto produto)
        {
            _context.Produtos.Remove(produto);
            _context.SaveChanges();
        }

        public List<Produto> ObterTodos()
        {
            return _context.Produtos
                .Include(p => p.Fornecedor)
                .OrderBy(p => p.Nome)
                .ToList();
        }

        public Produto? ObterPorId(Guid id)
        {
            return _context.Produtos
                .Include(p => p.Fornecedor)
                .FirstOrDefault(p => p.Id == id);
        }
    }
}