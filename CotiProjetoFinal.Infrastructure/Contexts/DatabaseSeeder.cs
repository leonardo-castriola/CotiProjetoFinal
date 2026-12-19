using CotiProjetoFinal.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace CotiProjetoFinal.Infrastructure.Contexts
{
    public static class DatabaseSeeder
    {
        public static void Inicializar(IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<DataContext>();
            var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("DatabaseSeeder");

            try
            {
                // Aplica migrations pendentes automaticamente (útil ao subir no Azure SQL)
                context.Database.Migrate();

                if (context.Fornecedores.Any())
                    return;

                var fornecedores = ObterFornecedoresMock();
                var produtos = ObterProdutosMock();

                context.Fornecedores.AddRange(fornecedores);
                context.Produtos.AddRange(produtos);
                context.SaveChanges();

                logger.LogInformation("Seed inicial concluído: {Fornecedores} fornecedores e {Produtos} produtos inseridos.",
                    fornecedores.Count, produtos.Count);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Erro ao executar migration/seed inicial do banco de dados.");
            }
        }

        public static List<Fornecedor> ObterFornecedoresMock() =>
        [
            new() { Id = Guid.Parse("191755A0-3063-4734-AA21-2A324140798F"), Nome = "Mercearia do Manoel" },
            new() { Id = Guid.Parse("902E49FD-F85F-4935-BE7B-47CC3CCF001D"), Nome = "Tesla empreendimentos" },
            new() { Id = Guid.Parse("A1000001-0000-0000-0000-000000000001"), Nome = "Distribuidora Tech Sul" },
            new() { Id = Guid.Parse("A1000002-0000-0000-0000-000000000002"), Nome = "Atacadão Paulista Alimentos" },
            new() { Id = Guid.Parse("A1000003-0000-0000-0000-000000000003"), Nome = "Casa & Escritório Express" },
            new() { Id = Guid.Parse("A1000004-0000-0000-0000-000000000004"), Nome = "EletroPrime Comercial" },
            new() { Id = Guid.Parse("A1000005-0000-0000-0000-000000000005"), Nome = "Laticínios Serra Verde" },
            new() { Id = Guid.Parse("A1000006-0000-0000-0000-000000000006"), Nome = "Papelaria Central Brasil" },
            new() { Id = Guid.Parse("A1000007-0000-0000-0000-000000000007"), Nome = "InfoMaster Componentes" },
            new() { Id = Guid.Parse("A1000008-0000-0000-0000-000000000008"), Nome = "Bebidas Carioca Distribuidora" },
            new() { Id = Guid.Parse("A1000009-0000-0000-0000-000000000009"), Nome = "Ferramentas & Cia Industrial" },
            new() { Id = Guid.Parse("A1000010-0000-0000-0000-000000000010"), Nome = "Higiene & Limpeza Total" }
        ];

        public static List<Produto> ObterProdutosMock() =>
        [
            // Mercearia do Manoel
            new() { Id = Guid.Parse("0C80D31B-1A69-4ABA-A71B-6B5CCD16F677"), Nome = "Coca-Cola 2lt", Preco = 10.99m, Quantidade = 30, FornecedorId = Guid.Parse("191755A0-3063-4734-AA21-2A324140798F") },
            new() { Id = Guid.Parse("45942F2A-FBD5-4B68-871B-81B87F5F5D11"), Nome = "Azeite de Oliva OLE", Preco = 19.99m, Quantidade = 5, FornecedorId = Guid.Parse("191755A0-3063-4734-AA21-2A324140798F") },

            // Tesla empreendimentos
            new() { Id = Guid.Parse("51E5F244-FFC2-4378-A6D5-26DC2A38D103"), Nome = "Mouse D33", Preco = 35.00m, Quantidade = 100, FornecedorId = Guid.Parse("902E49FD-F85F-4935-BE7B-47CC3CCF001D") },
            new() { Id = Guid.Parse("48BEC0BC-6799-4DA4-A27A-D52FA080F01C"), Nome = "Monitor 17\" pol", Preco = 459.99m, Quantidade = 30, FornecedorId = Guid.Parse("902E49FD-F85F-4935-BE7B-47CC3CCF001D") },

            // Distribuidora Tech Sul
            new() { Id = Guid.Parse("B2000001-0000-0000-0000-000000000001"), Nome = "Teclado Mecânico RGB", Preco = 249.90m, Quantidade = 18, FornecedorId = Guid.Parse("A1000001-0000-0000-0000-000000000001") },
            new() { Id = Guid.Parse("B2000001-0000-0000-0000-000000000002"), Nome = "Headset Gamer 7.1", Preco = 319.90m, Quantidade = 4, FornecedorId = Guid.Parse("A1000001-0000-0000-0000-000000000001") },

            // Atacadão Paulista Alimentos
            new() { Id = Guid.Parse("B2000002-0000-0000-0000-000000000001"), Nome = "Arroz Tipo 1 5kg", Preco = 28.50m, Quantidade = 60, FornecedorId = Guid.Parse("A1000002-0000-0000-0000-000000000002") },
            new() { Id = Guid.Parse("B2000002-0000-0000-0000-000000000002"), Nome = "Café Torrado e Moído 500g", Preco = 19.90m, Quantidade = 45, FornecedorId = Guid.Parse("A1000002-0000-0000-0000-000000000002") },

            // Casa & Escritório Express
            new() { Id = Guid.Parse("B2000003-0000-0000-0000-000000000001"), Nome = "Cadeira Ergonômica Presidente", Preco = 899.00m, Quantidade = 8, FornecedorId = Guid.Parse("A1000003-0000-0000-0000-000000000003") },
            new() { Id = Guid.Parse("B2000003-0000-0000-0000-000000000002"), Nome = "Mesa de Escritório 140cm", Preco = 549.90m, Quantidade = 3, FornecedorId = Guid.Parse("A1000003-0000-0000-0000-000000000003") },

            // EletroPrime Comercial
            new() { Id = Guid.Parse("B2000004-0000-0000-0000-000000000001"), Nome = "Nobreak 1200VA Bivolt", Preco = 629.00m, Quantidade = 12, FornecedorId = Guid.Parse("A1000004-0000-0000-0000-000000000004") },
            new() { Id = Guid.Parse("B2000004-0000-0000-0000-000000000002"), Nome = "Filtro de Linha 6 Tomadas", Preco = 49.90m, Quantidade = 35, FornecedorId = Guid.Parse("A1000004-0000-0000-0000-000000000004") },

            // Laticínios Serra Verde
            new() { Id = Guid.Parse("B2000005-0000-0000-0000-000000000001"), Nome = "Queijo Minas Padrão 500g", Preco = 34.90m, Quantidade = 22, FornecedorId = Guid.Parse("A1000005-0000-0000-0000-000000000005") },
            new() { Id = Guid.Parse("B2000005-0000-0000-0000-000000000002"), Nome = "Manteiga Extra com Sal 200g", Preco = 14.50m, Quantidade = 40, FornecedorId = Guid.Parse("A1000005-0000-0000-0000-000000000005") },

            // Papelaria Central Brasil
            new() { Id = Guid.Parse("B2000006-0000-0000-0000-000000000001"), Nome = "Resma Papel A4 500 Folhas", Preco = 29.90m, Quantidade = 90, FornecedorId = Guid.Parse("A1000006-0000-0000-0000-000000000006") },
            new() { Id = Guid.Parse("B2000006-0000-0000-0000-000000000002"), Nome = "Kit Canetas Esferográficas 12un", Preco = 18.90m, Quantidade = 50, FornecedorId = Guid.Parse("A1000006-0000-0000-0000-000000000006") },

            // InfoMaster Componentes
            new() { Id = Guid.Parse("B2000007-0000-0000-0000-000000000001"), Nome = "SSD NVMe 1TB PCIe 4.0", Preco = 429.90m, Quantidade = 15, FornecedorId = Guid.Parse("A1000007-0000-0000-0000-000000000007") },
            new() { Id = Guid.Parse("B2000007-0000-0000-0000-000000000002"), Nome = "Memória RAM DDR4 16GB", Preco = 239.00m, Quantidade = 2, FornecedorId = Guid.Parse("A1000007-0000-0000-0000-000000000007") },

            // Bebidas Carioca Distribuidora
            new() { Id = Guid.Parse("B2000008-0000-0000-0000-000000000001"), Nome = "Água Mineral 500ml Fardo 12un", Preco = 21.90m, Quantidade = 75, FornecedorId = Guid.Parse("A1000008-0000-0000-0000-000000000008") },
            new() { Id = Guid.Parse("B2000008-0000-0000-0000-000000000002"), Nome = "Suco Integral de Uva 1,5L", Preco = 17.90m, Quantidade = 28, FornecedorId = Guid.Parse("A1000008-0000-0000-0000-000000000008") },

            // Ferramentas & Cia Industrial
            new() { Id = Guid.Parse("B2000009-0000-0000-0000-000000000001"), Nome = "Furadeira de Impacto 650W", Preco = 289.90m, Quantidade = 11, FornecedorId = Guid.Parse("A1000009-0000-0000-0000-000000000009") },
            new() { Id = Guid.Parse("B2000009-0000-0000-0000-000000000002"), Nome = "Jogo de Chaves Combinadas 12pçs", Preco = 119.90m, Quantidade = 19, FornecedorId = Guid.Parse("A1000009-0000-0000-0000-000000000009") },

            // Higiene & Limpeza Total
            new() { Id = Guid.Parse("B2000010-0000-0000-0000-000000000001"), Nome = "Detergente Neutro 5L", Preco = 24.90m, Quantidade = 32, FornecedorId = Guid.Parse("A1000010-0000-0000-0000-000000000010") },
            new() { Id = Guid.Parse("B2000010-0000-0000-0000-000000000002"), Nome = "Álcool em Gel 70% 1L", Preco = 16.50m, Quantidade = 5, FornecedorId = Guid.Parse("A1000010-0000-0000-0000-000000000010") }
        ];
    }
}
