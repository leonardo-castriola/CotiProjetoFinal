using CotiProjetoFinal.Application.Interfaces;
using CotiProjetoFinal.Application.Services;
using CotiProjetoFinal.Domain.Interfaces.Repositories;
using CotiProjetoFinal.Infrastructure.Contexts;
using CotiProjetoFinal.Infrastructure.Email;
using CotiProjetoFinal.Infrastructure.Messaging;
using CotiProjetoFinal.Infrastructure.MongoDB;
using CotiProjetoFinal.Infrastructure.Repositories;
using CotiProjetoFinal.Infrastructure.Settings;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// EF Core - SQL Server
builder.Services.AddDbContext<DataContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Configurações (Settings)
builder.Services.Configure<RabbitMQSettings>(builder.Configuration.GetSection("RabbitMQSettings"));
builder.Services.Configure<MongoDBSettings>(builder.Configuration.GetSection("MongoDBSettings"));
builder.Services.Configure<EmailSettings>(builder.Configuration.GetSection("EmailSettings"));

// Injeção de Dependência - Repositórios e Serviços de Aplicação
builder.Services.AddScoped<IFornecedorRepository, FornecedorRepository>();
builder.Services.AddScoped<IProdutoRepository, ProdutoRepository>();
builder.Services.AddScoped<IFornecedorAppService, FornecedorAppService>();
builder.Services.AddScoped<IProdutoAppService, ProdutoAppService>();

// Mensageria, E-mail e Log no MongoDB
builder.Services.AddSingleton<RabbitMQConnectionProvider>();
builder.Services.AddSingleton<IMessageProducer, RabbitMQProducer>();
builder.Services.AddScoped<IEmailLogRepository, EmailLogRepository>();
builder.Services.AddScoped<EmailService>();
builder.Services.AddHostedService<ProdutoCadastradoConsumer>();

// CORS (liberado para o frontend Blazor)
builder.Services.AddCors(options =>
{
    options.AddPolicy("DefaultPolicy", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("DefaultPolicy");
app.UseAuthorization();
app.MapControllers();

app.Run();