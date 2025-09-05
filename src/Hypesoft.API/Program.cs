using System.Reflection;
using Serilog;
using FluentValidation;
using FluentValidation.AspNetCore;
using MediatR;
using AutoMapper;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.OpenApi.Models;

using Hypesoft.Infrastructure.Configurations;
using Hypesoft.Application.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// ---------- Logging ----------
builder.Host.UseSerilog((ctx, lc) =>
    lc.ReadFrom.Configuration(ctx.Configuration)
      .Enrich.FromLogContext()
      .WriteTo.Console());

// ---------- Infra ----------
builder.Services.AddInfrastructure(builder.Configuration);

// ---------- MediatR ----------
builder.Services.AddMediatR(cfg =>
    cfg.RegisterServicesFromAssemblies(Assembly.Load("Hypesoft.Application")));

// ---------- Validation ----------
builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddValidatorsFromAssembly(Assembly.Load("Hypesoft.Application"));

// ---------- AutoMapper ----------
builder.Services.AddAutoMapper(typeof(MappingProfiles).Assembly);

// ---------- Controllers ----------
builder.Services.AddControllers();

// ---------- Output Cache (ex.: dashboard) ----------
builder.Services.AddOutputCache(options =>
{
    options.AddPolicy("dash", b => b.Expire(TimeSpan.FromSeconds(30)));
});

// ---------- Middlewares DI ----------
builder.Services.AddTransient<Hypesoft.API.Middlewares.ErrorHandlingMiddleware>();
builder.Services.AddTransient<Hypesoft.API.Middlewares.CorrelationIdMiddleware>();

// ---------- Health checks ----------
builder.Services.AddHealthChecks();

// ---------- Rate Limiting ----------
builder.Services.AddRateLimiter(opt =>
{
    opt.AddFixedWindowLimiter("fixed", o =>
    {
        o.PermitLimit = 100;
        o.Window = TimeSpan.FromMinutes(1);
        o.QueueLimit = 0;
    });
});

// ---------- CORS (frontend local) ----------
builder.Services.AddCors(opt =>
{
    opt.AddPolicy("frontend", p =>
        p.WithOrigins("http://localhost:3000", "http://localhost:5173")
         .AllowAnyHeader()
         .AllowAnyMethod());
});

// ---------- Swagger (sem Bearer) ----------
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Hypesoft API", Version = "v1" });
});

var app = builder.Build();

// ---------- Dev Swagger ----------
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// ---------- Pipeline ----------
app.UseSerilogRequestLogging();

app.UseMiddleware<Hypesoft.API.Middlewares.CorrelationIdMiddleware>();
app.UseMiddleware<Hypesoft.API.Middlewares.ErrorHandlingMiddleware>();

app.UseOutputCache();
app.UseRateLimiter();

app.UseCors("frontend");

// (Sem autenticação/autorizações)

// Redirect raiz -> swagger
app.MapGet("/", () => Results.Redirect("/swagger"));

app.MapControllers().RequireRateLimiting("fixed");
app.MapHealthChecks("/health");

// ---------- Índices Mongo ----------
using (var scope = app.Services.CreateScope())
{
    var indexer = scope.ServiceProvider.GetRequiredService<MongoIndexInitializer>();
    await indexer.EnsureIndexesAsync();
}

app.Run();
