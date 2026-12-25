using SoapJournal.Api.Models;
using Microsoft.EntityFrameworkCore;
using SoapJournal.Api.Data;
using DotNetEnv;
using SoapJournal.Api.Services;

Env.Load();

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
var connString = Environment.GetEnvironmentVariable("DATABASE_URL");
builder.Services.AddDbContext<AppDBContext>(options => 
    options.UseMySql(connString, ServerVersion.AutoDetect(connString)));
builder.Services.AddTransient<IEmailService, MailKitEmailService>();

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "v1");
    });
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
