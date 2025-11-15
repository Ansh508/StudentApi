using MediatR;
using StudentApi.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddControllers();

// Register MediatR (scan this assembly)
builder.Services.AddMediatR(typeof(Program));

// Register in-memory repository
builder.Services.AddSingleton<IStudentRepository, InMemoryStudentRepository>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
