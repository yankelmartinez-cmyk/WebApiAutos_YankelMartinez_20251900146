using Microsoft.EntityFrameworkCore;
using WebApiAutos_YankelMartinez_20251900146.Features.Autos.AppServices;
using WebApiAutos_YankelMartinez_20251900146.Features.Autos.DomainServices;
using WebApiAutos_YankelMartinez_20251900146.Features.Autos.Interfaces;
using WebApiAutos_YankelMartinez_20251900146.Infrastructure.Databases;
using WebApiAutos_YankelMartinez_20251900146.Infrastructure.Interfaces;
using WebApiAutos_YankelMartinez_20251900146.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Base de datos
builder.Services.AddDbContext<AutosDbContext>(
    options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString(
            "DbAutosConnectionString"
        ),
        sqlOptions => sqlOptions.EnableRetryOnFailure(
            maxRetryCount: 5,
            maxRetryDelay: TimeSpan.FromSeconds(30),
            errorNumbersToAdd: null
        )
    )
);

// INYECCION DE DEPENDENCIAS

// Servicios para los autos
builder.Services.AddScoped<IAutosRepository, AutosRepository>();
builder.Services.AddScoped<IAutosAppService, AutosAppService>();

// Servicios para las categorias
builder.Services.AddScoped<ICategoriasRepository, CategoriasRepository>();
builder.Services.AddScoped<ICategoriasAppService, CategoriasAppService>();

// Servicios de dominio
builder.Services.AddScoped<AutosDomainService>();

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();