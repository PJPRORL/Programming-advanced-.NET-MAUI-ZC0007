using Scalar.AspNetCore;
using WebApi.Repositories;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers()
    .ConfigureApiBehaviorOptions(options =>
    {
        // geen automatische 400: elke methode kijkt ModelState zelf na
        options.SuppressModelStateInvalidFilter = true;
    });
builder.Services.AddOpenApi();

builder.Services.AddSingleton<IApparaatRepository, ApparaatRepository>();
builder.Services.AddSingleton<IReserveringRepository, ReserveringRepository>();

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
