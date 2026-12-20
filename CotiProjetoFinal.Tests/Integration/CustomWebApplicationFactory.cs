using CotiProjetoFinal.Application.Interfaces;
using CotiProjetoFinal.Domain.Interfaces.Repositories;
using CotiProjetoFinal.Infrastructure.Messaging;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;
using NSubstitute;

namespace CotiProjetoFinal.Tests.Integration
{
    public class CustomWebApplicationFactory : WebApplicationFactory<Program>
    {
        public IFornecedorRepository FornecedorRepositoryMock { get; } = Substitute.For<IFornecedorRepository>();
        public IProdutoRepository ProdutoRepositoryMock { get; } = Substitute.For<IProdutoRepository>();
        public IMessageProducer MessageProducerMock { get; } = Substitute.For<IMessageProducer>();
        public IEmailLogRepository EmailLogRepositoryMock { get; } = Substitute.For<IEmailLogRepository>();

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseEnvironment("Testing");

            builder.ConfigureServices(services =>
            {
                // Remove o BackgroundService do RabbitMQ para os testes rodarem sem broker externo
                var consumerDescriptor = services.FirstOrDefault(
                    d => d.ServiceType == typeof(IHostedService) && d.ImplementationType == typeof(ProdutoCadastradoConsumer));
                if (consumerDescriptor is not null)
                    services.Remove(consumerDescriptor);

                services.RemoveAll<IFornecedorRepository>();
                services.RemoveAll<IProdutoRepository>();
                services.RemoveAll<IMessageProducer>();
                services.RemoveAll<IEmailLogRepository>();

                services.AddSingleton(FornecedorRepositoryMock);
                services.AddSingleton(ProdutoRepositoryMock);
                services.AddSingleton(MessageProducerMock);
                services.AddSingleton(EmailLogRepositoryMock);
            });
        }
    }
}
