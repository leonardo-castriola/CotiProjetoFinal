using System.Globalization;
using CotiProjetoFinal.Application.Interfaces;
using CotiProjetoFinal.Application.Services;
using CotiProjetoFinal.Domain.Interfaces.Repositories;
using CotiProjetoFinal.Domain.Interfaces.Services;
using CotiProjetoFinal.Domain.Services;
using CotiProjetoFinal.Infrastructure.Contexts;
using CotiProjetoFinal.Infrastructure.Email;
using CotiProjetoFinal.Infrastructure.Messaging;
using CotiProjetoFinal.Infrastructure.MongoDB;
using CotiProjetoFinal.Infrastructure.Repositories;
using CotiProjetoFinal.Infrastructure.Settings;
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

// Aplica migrations pendentes e popula dados iniciais (quando o banco estiver vazio)
DatabaseSeeder.Inicializar(app.Services);

// Swagger habilitado em todos os ambientes para facilitar testes e validação no Azure
app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();
app.UseCors("DefaultPolicy");
app.UseAuthorization();
app.MapControllers();

app.Run();
