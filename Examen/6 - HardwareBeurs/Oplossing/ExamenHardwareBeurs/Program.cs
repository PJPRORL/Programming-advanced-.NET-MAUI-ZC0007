using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using ExamenHardwareBeurs.Data;
using ExamenHardwareBeurs.Repositories;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();

builder.Services.AddDbContext<HardwareBeursContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("PostgresConnection")));

builder.Services.AddScoped<ISprekerRepository, SprekerRepository>();
builder.Services.AddScoped<ISessieRepository, SessieRepository>();
builder.Services.AddScoped<IBezoekerRepository, BezoekerRepository>();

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
