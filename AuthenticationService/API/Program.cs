using System.Security.Claims;
using System.Text;
using AuthenticationService;
using AuthenticationService.Data;
using AuthenticationService.GrpcServices;
using AuthenticationService.Interfaces;
using System.Text.Json;
using Common.Auth;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using UserService.Protos;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"),
        postgres => postgres.MigrationsHistoryTable("__EFMigrationsHistory", "auth")));

// Add services to the container.

// JWTBearer setting
builder.Services.AddJwtAuth(builder.Configuration);

// CORS Setting
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        policy => policy
            .WithOrigins("http://localhost:3005", "http://localhost:3000")
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials()
        );
});

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
    });

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddAuthServices();

builder.Services.AddServiceGrpcClient<UserGrpc.UserGrpcClient>(builder.Configuration, "Grpc:UserService");
builder.Services.AddScoped<IUserClientService, GrpcUserClientService>();

builder.Services.AddServiceGrpcClient<UserSessionGrpc.UserSessionGrpcClient>(builder.Configuration, "Grpc:UserService");
builder.Services.AddScoped<GrpcUserSessionClientService>();


var configuration = builder.Configuration;

var app = builder.Build();

app.UseCors("AllowAll");

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
