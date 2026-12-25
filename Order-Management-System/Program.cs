using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OMS_Application.Common;
using OMS_Application.Feature.Products.Commands.CreateProduct;
using OMS_Application.Interface;
using OMS_Application.Profiles;
using OMS_Domain.Entities;
using OMS_Domain.Enums;
using OMS_Infrastructure.Context;
using OMS_Infrastructure.Repositories;
using System.Text.Json.Serialization;

// builder = the setup phase. No server is listening yet.
var builder = WebApplication.CreateBuilder(args);

// ---------- Services: everything the app needs, registered before it starts ----------

// AddControllers = turn on controllers. Order does not matter here, only that it is before Build.
builder.Services.AddControllers()
    .ConfigureApiBehaviorOptions(options =>
    {
        // Replace the default 400 body with our own, so every error looks the same.
        options.InvalidModelStateResponseFactory = context =>
        {
            var errors = context.ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage)
                .ToList();

            return new BadRequestObjectResult(new ResultResponse<object>
            {
                StatusCode = AppStatusCodesEnum.InvalidData,
                Message = "Invalid data",
                Errors = errors
            });
        };
    })
    .AddJsonOptions(options =>
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

// AddEndpointsApiExplorer = collects endpoint metadata (route, parameters) for OpenAPI to read.
builder.Services.AddEndpointsApiExplorer();

// AddSwaggerGen = builds openapi.json from that metadata. No UI yet, that comes below.
builder.Services.AddSwaggerGen();

// AddDbContext = the database connection. Scoped by default, one instance per request. Never make it Singleton.
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DC")));

// The repository and UoW share the request's DbContext, so they are Scoped too.
builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// AddMaps = scan the assembly for every class inheriting Profile and register it.
builder.Services.AddAutoMapper(cfg => cfg.AddMaps(typeof(UserProfile).Assembly));

// RegisterServicesFromAssembly = scan the assembly for every IRequestHandler and register it.
builder.Services.AddMediatR(cfg =>
    cfg.RegisterServicesFromAssembly(typeof(CreateProductCommand).Assembly));

// PasswordHasher uses PBKDF2 with a per-password salt. Scoped like any service used by a request.
builder.Services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();

// 2) Build = closes the service list and creates the container. Any Add after this line is ignored.
var app = builder.Build();

// ---------- Middleware: order matters here, the request flows down and the response flows back up ----------

// Swagger in development only. We do not want it exposed in production.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();     // serves openapi.json
    app.UseSwaggerUI();   // serves the UI you call the endpoints from
}

// Any http request is redirected to https before anything else.
app.UseHttpsRedirection();

// UseAuthentication goes here once JWT lands. It must come before UseAuthorization.
// app.UseAuthentication();

// UseAuthorization = checks whether the user is allowed on this endpoint. It needs Authentication first to know who they are.
app.UseAuthorization();

// MapControllers = binds the routes to the controllers. Last step before running.
app.MapControllers();

// A simple endpoint for CI and monitoring. It answers without touching the database.
app.MapGet("/health", () => Results.Ok(new { status = "Healthy" }));

// app.Run = the server starts accepting requests here.
app.Run();

// Lets integration tests host the API in memory.
public partial class Program { }