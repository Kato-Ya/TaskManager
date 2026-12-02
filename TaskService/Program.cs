using Microsoft.EntityFrameworkCore;
using TaskService.Data;
using TaskService.Configurations;
using TaskService.Interfaces;
using TaskService;
using Ardalis.Specification;
using Ardalis.Specification.EntityFrameworkCore;
using Common.Auth;
using NotificationService.Protos;
using TaskService.GrpcServices;
using UserService.Protos;


var builder = WebApplication.CreateBuilder(args);

// JWTBearer setting
builder.Services.AddJwtAuth(builder.Configuration);

// CORS setting
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        policy => policy
            .WithOrigins("http://localhost:3005")
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials()
    );
});

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// Add services to the container.
builder.Services.AddServiceGrpcClient<UserGrpc.UserGrpcClient>(builder.Configuration, "Grpc:UserService");
builder.Services.AddScoped<GrpcUserClientService>();

builder.Services.AddServiceGrpcClient<NotificationGrpc.NotificationGrpcClient>(builder.Configuration, "Grpc:NotificationService");
builder.Services.AddScoped<GrpcNotificationClientService>();


builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddTaskServices();
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowAll");

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();

public partial class Program;
