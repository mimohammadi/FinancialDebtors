using Api.Middlewares;
using Application.Interfaces;
using Application.Services;
using Domain.Entities.Debtors;
using Domain.Entities.Warnings;
using Infrastructure;
using Infrastructure.Repositories;
using Infrastructure.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
var connetctionString = builder.Configuration.GetConnectionString("DefaultConnectionString");
builder.Services.AddDbContext<DataBaseContext>(options =>
    options.UseSqlServer(connetctionString));

builder.Services.AddScoped<IWarningRepository, WarningRepository>();
builder.Services.AddScoped<IDebtorRepository, DebtorRepository>();
builder.Services.AddScoped<IWarningDomainService, WarningDomainService>();


builder.Services.AddScoped<IDebtorService, DebtorService>();
builder.Services.AddScoped<IWarningService, WarningService>();



builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseErrorHandlingMiddleware();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();



public static class ErrorHandlingMiddlewareExtensions
{
    public static IApplicationBuilder UseErrorHandlingMiddleware(this IApplicationBuilder builder)
    {
        return builder.UseMiddleware<ErrorHandlingMiddleware>();
    }
}