using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using SistemaDeportivo;
using SistemaDeportivo.AutoMapper;
using SistemaDeportivo.Data;
using SistemaDeportivo.IRepository;
using SistemaDeportivo.Models;
using SistemaDeportivo.Patterns.Factory;
using SistemaDeportivo.Repository;
using SistemaDeportivo.Reporitory.Jwt;
using SistemaDeportivo.Services;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

var platformPort = Environment.GetEnvironmentVariable("PORT");
if (!string.IsNullOrWhiteSpace(platformPort))
{
    builder.WebHost.UseUrls($"http://0.0.0.0:{platformPort}");
}

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddAutoMapper(typeof(UsuarioMapper));

var jwtKey = builder.Configuration["Jwt:Key"] ?? throw new InvalidOperationException("Jwt:Key no esta configurado.");

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidAudience = builder.Configuration["Jwt:Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
    };
});

var connectionString = RailwayConnectionString.GetPostgresConnectionString(builder.Configuration)
    ?? throw new InvalidOperationException("No hay cadena de conexion configurada.");

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(connectionString));

builder.Services.AddScoped<IJwtRepo, JwtRepo>();
builder.Services.AddScoped<IUsuarioRepository, UsuarioRepository>();
builder.Services.AddScoped<IActividadRepository, ActividadRepository>();
builder.Services.AddScoped<IReservaRepository, ReservaRepository>();
builder.Services.AddScoped<IReporteRepository, ReporteRepository>();
builder.Services.AddScoped<IUsuarioFactory, UsuarioFactory>();
builder.Services.AddSingleton<IAuditoriaService, AuditoriaService>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("Frontend", policy =>
    {
        var origins = builder.Configuration["Cors:AllowedOrigins"]?
            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        if (origins is { Length: > 0 })
        {
            policy.WithOrigins(origins)
                  .AllowAnyMethod()
                  .AllowAnyHeader();
        }
        else
        {
            policy.AllowAnyOrigin()
                  .AllowAnyMethod()
                  .AllowAnyHeader();
        }
    });
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    var auditoria = scope.ServiceProvider.GetRequiredService<IAuditoriaService>();
    var adminCorreo = builder.Configuration["AdminSeed:Correo"] ?? "admin@centrodeportivo.com";
    var adminPassword = builder.Configuration["AdminSeed:Password"] ?? "Admin123";
    var adminNombre = builder.Configuration["AdminSeed:Nombre"] ?? "Administrador";

    try
    {
        await context.Database.MigrateAsync();

        var existeAdmin = await context.Usuarios.AnyAsync(u => u.Rol == "Admin" || u.Rol == "Administrador");
        if (!existeAdmin)
        {
            context.Usuarios.Add(new Usuario
            {
                Nombre = adminNombre,
                Correo = adminCorreo,
                Password = BCrypt.Net.BCrypt.HashPassword(adminPassword),
                Telefono = null,
                Rol = "Admin"
            });

            await context.SaveChangesAsync();
            auditoria.Registrar("Admin inicial creado", $"Correo {adminCorreo}");
        }
    }
    catch (Exception ex)
    {
        app.Logger.LogWarning(ex, "No se pudo crear el administrador inicial. Verifique la conexion a la base de datos.");
    }
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

if (app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

app.UseRouting();
app.UseCors("Frontend");
app.UseAuthentication();
app.UseAuthorization();
app.MapGet("/", () => Results.Ok(new { mensaje = "SistemaDeportivo API activa" }));
app.MapGet("/health", () => Results.Ok(new { status = "ok" }));
app.MapControllers();
app.Run();
