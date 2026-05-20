using ClienteOrders.Auth.API;
using ClienteOrders.Auth.API.Middlewares;
using ClienteOrders.Application;
using ClienteOrders.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddAuthApiServices();
builder.Services.AddApplicationServices();
builder.Services.AddInfrastructureServices(builder.Configuration);

var app = builder.Build();

app.UseMiddleware<ExceptionHandlingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    app.UseHttpsRedirection();
}

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();

public partial class Program { }
