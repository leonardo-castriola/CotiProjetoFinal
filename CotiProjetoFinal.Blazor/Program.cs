using System.Globalization;
using CotiProjetoFinal.Blazor.Components;
using CotiProjetoFinal.Blazor.Services;

var culturaPtBr = (CultureInfo)CultureInfo.InvariantCulture.Clone();
culturaPtBr.NumberFormat.CurrencySymbol = "R$ ";
culturaPtBr.NumberFormat.CurrencyDecimalSeparator = ",";
culturaPtBr.NumberFormat.CurrencyGroupSeparator = ".";
culturaPtBr.NumberFormat.NumberDecimalSeparator = ",";
culturaPtBr.NumberFormat.NumberGroupSeparator = ".";

CultureInfo.DefaultThreadCurrentCulture = culturaPtBr;
CultureInfo.DefaultThreadCurrentUICulture = culturaPtBr;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Configuração do HttpClient apontando para a API
var apiBaseUrl = builder.Configuration["ApiSettings:BaseUrl"] ?? "http://localhost:5226/";

builder.Services.AddScoped(sp => new HttpClient
{
    BaseAddress = new Uri(apiBaseUrl)
});

// Serviços de consumo da API
builder.Services.AddScoped<FornecedorApiService>();
builder.Services.AddScoped<ProdutoApiService>();
builder.Services.AddScoped<EmailLogApiService>();

var app = builder.Build();

app.Use(async (context, next) =>
{
    CultureInfo.CurrentCulture = culturaPtBr;
    CultureInfo.CurrentUICulture = culturaPtBr;
    await next();
});

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();