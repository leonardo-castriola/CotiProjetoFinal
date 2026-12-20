using CotiProjetoFinal.Domain.Entities;
using CotiProjetoFinal.Domain.Interfaces.Repositories;
using CotiProjetoFinal.Infrastructure.Contexts;
using Microsoft.EntityFrameworkCore;

namespace CotiProjetoFinal.Infrastructure.Repositories
{
    public class FornecedorRepository : IFornecedorRepository
    {
        private readonly DataContext _context;

        public FornecedorRepository(DataContext context)
        {
            _context = context;
        }

        public async Task AdicionarAsync(Fornecedor fornecedor, CancellationToken cancellationToken = default)
        {
            await _context.Fornecedores.AddAsync(fornecedor, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task AtualizarAsync(Fornecedor fornecedor, CancellationToken cancellationToken = default)
        {
            _context.Fornecedores.Update(fornecedor);
            await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task ExcluirAsync(Fornecedor fornecedor, CancellationToken cancellationToken = default)
        {
            _context.Fornecedores.Remove(fornecedor);
            await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task<List<Fornecedor>> ObterTodosAsync(string? busca = null, int? pagina = null, int? tamanho = null, CancellationToken cancellationToken = default)
        {
            var query = _context.Fornecedores.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(busca))
            {
                var termo = busca.Trim();
                query = query.Where(f => f.Nome.Contains(termo));
            }

            query = query.OrderBy(f => f.Nome);

            if (pagina.HasValue && tamanho.HasValue && pagina > 0 && tamanho > 0)
            {
                var pageSize = Math.Min(tamanho.Value, 100);
                query = query.Skip((pagina.Value - 1) * pageSize).Take(pageSize);
            }

            return await query.ToListAsync(cancellationToken);
        }

        public async Task<Fornecedor?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return await _context.Fornecedores
                .FirstOrDefaultAsync(f => f.Id == id, cancellationToken);
        }

        public async Task<bool> PossuiProdutosAsync(Guid fornecedorId, CancellationToken cancellationToken = default)
        {
            return await _context.Produtos
                .AnyAsync(p => p.FornecedorId == fornecedorId, cancellationToken);
        }
    }
}
