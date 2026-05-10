using System.Globalization;
using API_PAQUETERIA.Common;
using Dapper;

CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;
CultureInfo.DefaultThreadCurrentUICulture = CultureInfo.InvariantCulture;

SqlMapper.AddTypeHandler(new DateOnlyTypeHandler());

var builder = WebApplication.CreateBuilder(args);

// Servicios
builder.Services.AddControllers();
builder.Services.AddFluentValidationConfig();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Registrar DbContext (conexion a BD)
builder.Services.AddSingleton<API_PAQUETERIA.Data.DbContext>();

// Registrar Services
builder.Services.AddScoped<API_PAQUETERIA.Features.Clientes.ClienteService>();
builder.Services.AddScoped<API_PAQUETERIA.Features.Paquetes.PaqueteService>();
builder.Services.AddScoped<API_PAQUETERIA.Features.Notificaciones.NotificacionService>();
builder.Services.AddScoped<API_PAQUETERIA.Features.Repartidores.RepartidorService>();

// CORS - para que el FRONT pueda conectarse
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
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

app.UseCors("AllowAll");
app.UseAuthorization();
app.MapControllers();

app.Run();
