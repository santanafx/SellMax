using Infrastructure;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddDbContext<SellmaxDbContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("SellmaxCs")));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
  app.MapOpenApi();
  app.UseSwaggerUI(options => options.SwaggerEndpoint("/openapi/v1.json", "Sellmax"));
}

app.UseHttpsRedirection();

app.MapControllers();

app.Run();