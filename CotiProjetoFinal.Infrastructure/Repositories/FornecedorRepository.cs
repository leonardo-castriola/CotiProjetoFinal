using CotiProjetoFinal.Domain.Entities;
using CotiProjetoFinal.Domain.Interfaces.Repositories;
using CotiProjetoFinal.Infrastructure.Contexts;

namespace CotiProjetoFinal.Infrastructure.Repositories
{
    public class FornecedorRepository : IFornecedorRepository
    {
        private readonly DataContext _context;

        public FornecedorRepository(DataContext context)
        {
            _context = context;
        }

        public void Adicionar(Fornecedor fornecedor)
        {
            _context.Fornecedores.Add(fornecedor);
            _context.SaveChanges();
        }

        public void Atualizar(Fornecedor fornecedor)
        {
            _context.Fornecedores.Update(fornecedor);
            _context.SaveChanges();
        }

        public void Excluir(Fornecedor fornecedor)
        {
            _context.Fornecedores.Remove(fornecedor);
            _context.SaveChanges();
        }

        public List<Fornecedor> ObterTodos()
        {
            return _context.Fornecedores
                .OrderBy(f => f.Nome)
                .ToList();
        }

        public Fornecedor? ObterPorId(Guid id)
        {
            return _context.Fornecedores
                .FirstOrDefault(f => f.Id == id);
        }

        public bool PossuiProdutos(Guid fornecedorId)
        {
            return _context.Produtos
                .Any(p => p.FornecedorId == fornecedorId);
        }
    }
}