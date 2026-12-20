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

        public async Task AdicionarAsync(Produto produto, CancellationToken cancellationToken = default)
        {
            await _context.Produtos.AddAsync(produto, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task AtualizarAsync(Produto produto, CancellationToken cancellationToken = default)
        {
            _context.Produtos.Update(produto);
            await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task ExcluirAsync(Produto produto, CancellationToken cancellationToken = default)
        {
            _context.Produtos.Remove(produto);
            await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task<List<Produto>> ObterTodosAsync(string? busca = null, int? pagina = null, int? tamanho = null, CancellationToken cancellationToken = default)
        {
            var query = _context.Produtos
                .AsNoTracking()
                .Include(p => p.Fornecedor)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(busca))
            {
                var termo = busca.Trim();
                query = query.Where(p => p.Nome.Contains(termo));
            }

            query = query.OrderBy(p => p.Nome);

            if (pagina.HasValue && tamanho.HasValue && pagina > 0 && tamanho > 0)
            {
                var pageSize = Math.Min(tamanho.Value, 100);
                query = query.Skip((pagina.Value - 1) * pageSize).Take(pageSize);
            }

            return await query.ToListAsync(cancellationToken);
        }

        public async Task<Produto?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return await _context.Produtos
                .Include(p => p.Fornecedor)
                .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
        }
    }
}
