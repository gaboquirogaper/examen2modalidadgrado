using Microsoft.EntityFrameworkCore;
using RestauranteAPI.Data;

var builder = WebApplication.CreateBuilder(args);

// Configuración de Base de Datos en Memoria
builder.Services.AddDbContext<RestauranteContext>(opt => opt.UseInMemoryDatabase("RestauranteDB"));

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configurar Swagger
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();

app.Run();