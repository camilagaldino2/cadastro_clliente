
using backendbiblioteca.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

// Registra a classe responsável pela conexão com o banco
builder.Services.AddSingleton<ConexaoBanco>();

var app = builder.Build();

app.MapControllers();

app.Run();
