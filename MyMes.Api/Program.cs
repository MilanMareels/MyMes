using Microsoft.EntityFrameworkCore;
using MyMes.Domain.Mappings;
using MyMes.Core.Services;
using MyMes.Core.Services.Interfaces;
using MyMes.Infrastructure.Context;
using MyMes.Infrastructure.Repositorys;
using MyMes.Infrastructure.Repositorys.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// Schrijf niet naar de Windows Event Log (vereist admin-rechten);
// gebruik alleen de console-logger.
builder.Logging.ClearProviders();
builder.Logging.AddConsole();

// Add services to the container.

builder.Services.AddControllers().AddJsonOptions(options =>
{
    options.JsonSerializerOptions.Converters.Add(new System.Text.Json.Serialization.JsonStringEnumConverter());
});
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<MyMesContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Alles to fix!
builder.Services.AddScoped<IProductsRepository, ProductsRepository>();
builder.Services.AddScoped<IProductsService, ProductsService>();
builder.Services.AddScoped<IExternalMessagesQueService, ExternalMessagesQueService>();
builder.Services.AddScoped<IExternalMessagesQueRepository, ExternalMessagesQueRepository>();

// Mappings
builder.Services.AddSingleton<ProductMapper>();
builder.Services.AddSingleton<ExternalMessagesQueMapper>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<MyMesContext>();
    await dbContext.Database.MigrateAsync();
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    app.MapOpenApi();
}

app.UseAuthorization();

app.MapControllers();

app.Run();
