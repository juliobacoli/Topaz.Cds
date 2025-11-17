using Microsoft.EntityFrameworkCore;
using Topaz.Cds.Application.Interfaces;
using Topaz.Cds.Application.Mappings;
using Topaz.Cds.Application.Services;
using Topaz.Cds.Domain.Interfaces;
using Topaz.Cds.Infrastructure.Data;
using Topaz.Cds.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddScoped<ICdService, CdService>();
builder.Services.AddScoped<ICdRepository, CdRepository>();
builder.Services.AddAutoMapper(cfg =>
{
    cfg.AddProfile<ApplicationProfile>();
});

// Configuração do CORS para o Angular
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular", policy =>
    {
        policy.WithOrigins("http://localhost:4200") // URL do Angular
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});

builder.Services.AddDbContext<TopazCdsContext>(opt =>
    opt.UseSqlServer(builder.Configuration.GetConnectionString("Default")));

var app = builder.Build();

app.UseCors("AllowAngular");

app.UseRouting();
app.UseAuthorization();

app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();

app.Run();
