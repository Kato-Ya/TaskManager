using UserService;
using Ardalis.Specification;
using Ardalis.Specification.EntityFrameworkCore;
using Common.Auth;
using Microsoft.EntityFrameworkCore;
using UserService.Data;
using UserService.GrpcServices;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));


// Add services to the container.

// JWTBearer setting
builder.Services.AddJwtAuth(builder.Configuration);
builder.Services.AddGrpcCertificateAuth(builder.Configuration);
builder.Services.AddAuthorization(options =>
{
    options.AddGrpcServicePolicy("GrpcAuthService", "authservice");
    options.AddGrpcServicePolicy("GrpcUserLookup", "authservice", "taskservice", "chatservice");
});

// CORS Setting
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
builder.Services.AddUserServices();

builder.Services.AddGrpc();


var app = builder.Build();

app.UseCors("AllowAll");

app.MapGrpcService<GrpcUserServerService>();
app.MapGrpcService<GrpcUserSessionServerService>();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Keep the development REST listener separate from the internal gRPC HTTPS port.
if (!app.Environment.IsDevelopment() || app.Configuration.GetValue("HttpsRedirection:Enabled", true))
{
    app.UseHttpsRedirection();
}

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();

public partial class Program;
