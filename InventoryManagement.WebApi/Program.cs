using DotNetEnv;
using InventoryManagement.Application.Common;
using InventoryManagement.Application.Products.Commands;
using InventoryManagement.Application.Services;
using InventoryManagement.Domain.Repositories;
using InventoryManagement.Infrastructure;
using InventoryManagement.Infrastructure.Repositories;
using InventoryManagement.Infrastructure.Time;
using Microsoft.EntityFrameworkCore;
using FluentValidation;

namespace InventoryManagement.WebApi;

public class Program
{
    public static void Main(string[] args)
    {
        Env.Load();

        var builder = WebApplication.CreateBuilder(args);

        var connectionString =
            Environment.GetEnvironmentVariable("DATABASE")
            ?? builder.Configuration.GetConnectionString("Database");

        builder.Services.AddDbContext<InventoryDbContext>(options =>
        {
            options.UseSqlite(connectionString);
        });

        builder.Services.AddControllers();
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen();

        builder.Services.AddMediatR(cfg =>
        {
            cfg.RegisterServicesFromAssembly(typeof(CreateProductCommand).Assembly);
        });

        builder.Services.AddScoped<IProductRepository, ProductRepository>();
        builder.Services.AddScoped<IProductRepository, ProductRepository>();
        builder.Services.AddScoped<IOrderRepository, OrderRepository>();
        builder.Services.AddScoped<ICustomerRepository, CustomerRepository>();
        builder.Services.AddScoped<IDiscountService, DiscountService>();
        builder.Services.AddScoped<IDateTimeProvider, DateTimeProvider>();

        builder.Services.AddValidatorsFromAssemblyContaining<CreateProductCommand>();

        var app = builder.Build();

        app.UseSwagger();
        app.UseSwaggerUI();

        app.MapControllers();

        app.Run();
    }
}