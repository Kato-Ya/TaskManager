using ChatService;
using ChatService.Data;
using ChatService.GrpcServices;
using ChatService.Hubs;
using ChatService.Interfaces;
//using ChatService.Protos;
using UserService.Protos;
using ChatService.Services;
using Common.Auth;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using NotificationService.Protos;
using StackExchange.Redis;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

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

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

var configuration = builder.Configuration;
var redisConnectionString = configuration.GetConnectionString("Redis")
    ?? throw new InvalidOperationException("ConnectionStrings:Redis is not configured.");

builder.Services.AddSingleton<IConnectionMultiplexer>(_ =>
    ConnectionMultiplexer.Connect(redisConnectionString));

// SignalR + Redis backplane
builder.Services.AddSignalR()
    .AddStackExchangeRedis(redisConnectionString);

builder.Services.AddServiceGrpcClient<UserGrpc.UserGrpcClient>(configuration, "Grpc:UserService");
builder.Services.AddServiceGrpcClient<NotificationGrpc.NotificationGrpcClient>(configuration, "Grpc:NotificationService");

builder.Services.AddScoped<IChatService, ChatService.Services.ChatService>();
builder.Services.AddScoped<IUserClientService, GrpcUserClientService>();
builder.Services.AddScoped<INotificationClientService, GrpcNotificationClientService>();
builder.Services.AddMessageServices();

var app = builder.Build();

app.UseCors("AllowAll");

//Keep tracking
//using (var scope = app.Services.CreateScope())
//{
//    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
//    db.Database.EnsureCreated();
//}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapHub<ChatHub>("/chatHub");
app.MapControllers();

app.Run();

public partial class Program;
