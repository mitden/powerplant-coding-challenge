using PowerplantPlan.Api.ExceptionHandlers;
using PowerplantPlan.Application;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddControllers();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddApplication();
builder.Services.AddProblemDetails();

var app = builder.Build();

app.UseExceptionHandler();


app.MapOpenApi();
app.MapScalarApiReference();




app.MapControllers();

app.Run("http://*:8888");


namespace PowerplantPlan.Api
{
    public partial class Program { }
}