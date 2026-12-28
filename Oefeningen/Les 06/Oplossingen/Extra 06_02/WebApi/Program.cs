using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using WebApi.Data;
using WebApi.Repositories;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();

builder.Services.AddDbContext<VentilatorContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("PostgresConnection")));

builder.Services.AddScoped<IVentilatorRepository, VentilatorRepository>();
builder.Services.AddScoped<IWijzigingRepository, WijzigingRepository>();
builder.Services.AddScoped<IBehuizingRepository, BehuizingRepository>();
builder.Services.AddScoped<ICompatibiliteitRepository, CompatibiliteitRepository>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
