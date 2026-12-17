using FileStore.Models;
using FileStore.Services;
using FileStore.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

namespace FileStore;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        var connectionString = builder.Configuration.GetConnectionString("Mysql")
            ?? throw new InvalidOperationException("Connection string 'Mysql' not found.");

        builder.Services.AddDbContext<FileStoreContext>(options =>
        {
            options.UseMySQL(connectionString);
        });

        builder.Services.AddScoped<MemoryStream>();
        builder.Services.AddScoped<IStore, Store>();

        // Add services to the container.
        builder.Services.AddControllers();
        builder.Services.AddAuthorization();

        // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
        builder.Services.AddOpenApi();

        var app = builder.Build();

        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
            app.MapScalarApiReference();
        }

        app.UseHttpsRedirection();

        app.UseAuthorization();

        app.MapControllers();
        
        app.Run();
    }
}