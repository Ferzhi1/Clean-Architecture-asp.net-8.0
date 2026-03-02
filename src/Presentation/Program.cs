using Application.Exceptions;
using Application.Mappings;
using AutoMapper;
using Infrastructure.DependencyInjection;
using MediatR;
using Microsoft.Extensions.Hosting;
using Presentation.Extensions;
using Presentation.Middlewares;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

// Infrastructure services
builder.Services.AddInfrastructureServices(connectionString);

// Application services
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssemblies(
    typeof(Program).Assembly,
    AppDomain.CurrentDomain.GetAssemblies()
        .Where(a => a.GetName().Name?.StartsWith("Application") ?? false)
        .FirstOrDefault() ?? typeof(Program).Assembly
));

// AutoMapper
builder.Services.AddAutoMapper(typeof(UserMappingProfile).Assembly);

// Presentation services
builder.Services.AddPresentationServices();

var app = builder.Build();

// Configure the HTTP request pipeline.
app.UseMiddleware<ExceptionHandlingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("AllowAll");
app.UseAuthorization();
app.MapControllers();

app.Run();
