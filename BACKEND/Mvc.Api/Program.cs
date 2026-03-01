using DbModel.demoDb;
using Microsoft.EntityFrameworkCore;
using Mvc.Bussnies.InstrumentoB;
using Mvc.Bussnies.InstrumentoTipoB;
using Mvc.Repository.InstrumentoRepo.Contratos;
using Mvc.Repository.InstrumentoRepo.Implementacion;
using Mvc.Repository.InstrumentoTipoRepo.Contratos;
using Mvc.Repository.InstrumentoTipoRepo.Implementacion;

var builder = WebApplication.CreateBuilder(args);

// Configurar la conexión a la base de datos
builder.Services.AddDbContext<_demoContext>(options =>
{
    var connectionString = builder.Configuration.GetConnectionString("demoDb");
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString));
});

// Inyección de dependencias
builder.Services.AddScoped<IInstrumentoRepository, InstrumentoRepository>();
builder.Services.AddScoped<IInstrumentoBussnies, InstrumentoBussnies>();

builder.Services.AddScoped<IInstrumentoTipoRepository, InstrumentoTipoRepository>();
builder.Services.AddScoped<IInstrumentoTipoBussnies, InstrumentoTipoBussnies>();

// Configurar CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

builder.Services.AddControllers();
builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseCors("AllowAll");
app.UseAuthorization();
app.MapControllers();

app.Run();