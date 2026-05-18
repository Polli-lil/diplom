using Application.Services.Directories;
using Application.Services.Types;
using Domain.Interfaces;
using Infrastructure;
using Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddScoped<ITypeRepository, TypeRepository>();
builder.Services.AddScoped<ICreatureDirectoryRepository, CreatureDirectoryRepository>();

builder.Services.AddScoped<ITypeDirectoryService, TypeDirectoryService>();
builder.Services.AddScoped<ICreatureDirectoryService, CreatureDirectoryService>();


builder.Services.AddDbContext<DatabaseContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("Host=localhost;Port=5432;Database=atlas_db;Username=postgres;Password=1234")));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
