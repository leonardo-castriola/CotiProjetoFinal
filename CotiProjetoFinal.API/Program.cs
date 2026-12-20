using System.Globalization;
using System.Text.Json;
using CotiProjetoFinal.API.Middlewares;
using CotiProjetoFinal.Application.Interfaces;
using CotiProjetoFinal.Application.Services;
using CotiProjetoFinal.Domain.Interfaces.Repositories;
using CotiProjetoFinal.Domain.Interfaces.Services;
using CotiProjetoFinal.Domain.Services;
using CotiProjetoFinal.Infrastructure.Contexts;
using CotiProjetoFinal.Infrastructure.Email;
using CotiProjetoFinal.Infrastructure.HealthChecks;
using CotiProjetoFinal.Infrastructure.Messaging;
using CotiProjetoFinal.Infrastructure.MongoDB;
using CotiProjetoFinal.Infrastructure.Repositories;
using CotiProjetoFinal.Infrastructure.Settings;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

var culturaPtBr = (CultureInfo)CultureInfo.InvariantCulture.Clone();
culturaPtBr.NumberFormat.CurrencySymbol = "R$ ";
culturaPtBr.NumberFormat.CurrencyDecimalSeparator = ",";
culturaPtBr.NumberFormat.CurrencyGroupSeparator = ".";
culturaPtBr.NumberFormat.NumberDecimalSeparator = ",";
culturaPtBr.NumberFormat.NumberGroupSeparator = ".";

CultureInfo.DefaultThreadCurrentCulture = culturaPtBr;
CultureInfo.DefaultThreadCurrentUICulture = culturaPtBr;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Tratamento global de exceções (ProblemDetails RFC 7807)
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

// EF Core - SQL Server (com resiliência a falhas transitórias para Azure SQL)
builder.Services.AddDbContext<DataContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        sqlOptions => sqlOptions.EnableRetryOnFailure(
            maxRetryCount: 5,
            maxRetryDelay: TimeSpan.FromSeconds(10),
            errorNumbersToAdd: null)));

// Configurações (Settings)
builder.Services.Configure<RabbitMQSettings>(builder.Configuration.GetSection("RabbitMQSettings"));
builder.Services.Configure<MongoDBSettings>(builder.Configuration.GetSection("MongoDBSettings"));
builder.Services.Configure<EmailSettings>(builder.Configuration.GetSection("EmailSettings"));

// Injeção de Dependência - Repositórios, Serviços de Domínio e Serviços de Aplicação
builder.Services.AddScoped<IFornecedorRepository, FornecedorRepository>();
builder.Services.AddScoped<IProdutoRepository, ProdutoRepository>();
builder.Services.AddScoped<IFornecedorDomainService, FornecedorDomainService>();
builder.Services.AddScoped<IProdutoDomainService, ProdutoDomainService>();
builder.Services.AddScoped<IFornecedorAppService, FornecedorAppService>();
builder.Services.AddScoped<IProdutoAppService, ProdutoAppService>();

// Mensageria, E-mail e Log no MongoDB (MongoClient registrado como Singleton)
builder.Services.AddSingleton<IMongoClient>(sp =>
{
    var mongoSettings = sp.GetRequiredService<IOptions<MongoDBSettings>>().Value;
    return new MongoClient(mongoSettings.ConnectionString);
});
builder.Services.AddSingleton<RabbitMQConnectionProvider>();
builder.Services.AddSingleton<IMessageProducer, RabbitMQProducer>();
builder.Services.AddScoped<IEmailLogRepository, EmailLogRepository>();
builder.Services.AddScoped<EmailService>();
builder.Services.AddHostedService<ProdutoCadastradoConsumer>();

// Health Checks (SQL Server, MongoDB e RabbitMQ)
builder.Services.AddHealthChecks()
    .AddCheck<SqlServerHealthCheck>("sqlserver")
    .AddCheck<MongoDbHealthCheck>("mongodb")
    .AddCheck<RabbitMqHealthCheck>("rabbitmq");

// CORS configurável por ambiente (appsettings.json / appsettings.Production.json)
var allowedOrigins = builder.Configuration.GetSection("CorsSettings:AllowedOrigins").Get<string[]>() ?? [];

builder.Services.AddCors(options =>
{
    options.AddPolicy("DefaultPolicy", policy =>
    {
        if (allowedOrigins.Length > 0)
        {
            policy.WithOrigins(allowedOrigins)
                  .AllowAnyMethod()
                  .AllowAnyHeader();
        }
        else if (builder.Environment.IsDevelopment())
        {
            policy.AllowAnyOrigin()
                  .AllowAnyMethod()
                  .AllowAnyHeader();
        }
    });
});

var app = builder.Build();

// Aplica migrations pendentes e popula dados iniciais (exceto em testes de integração)
if (!app.Environment.IsEnvironment("Testing"))
{
    DatabaseSeeder.Inicializar(app.Services);
}

app.UseExceptionHandler();

// Swagger habilitado em todos os ambientes para facilitar testes e validação no Azure
app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();
app.UseCors("DefaultPolicy");
app.UseAuthorization();
app.MapControllers();

app.MapHealthChecks("/health", new HealthCheckOptions
{
    ResponseWriter = async (context, report) =>
    {
        context.Response.ContentType = "application/json";
        var payload = new
        {
            status = report.Status.ToString(),
            duracaoTotalMs = Math.Round(report.TotalDuration.TotalMilliseconds, 2),
            verificacoes = report.Entries.Select(e => new
            {
                nome = e.Key,
                status = e.Value.Status.ToString(),
                descricao = e.Value.Description,
                duracaoMs = Math.Round(e.Value.Duration.TotalMilliseconds, 2)
            })
        };

        await context.Response.WriteAsync(JsonSerializer.Serialize(payload));
    }
});

app.Run();

public partial class Program { }
