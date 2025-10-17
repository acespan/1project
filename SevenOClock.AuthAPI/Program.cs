using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Serilog;
using Serilog.Sinks.Grafana.Loki;
using SevenOClock.AuthAPI.Application.Abstractions;
using SevenOClock.AuthAPI.Application.UseCases;
using SevenOClock.AuthAPI.Domain.Entity;
using SevenOClock.AuthAPI.Infrastructure.DataBaseContext;
using SevenOClock.AuthAPI.Infrastructure.Messaging;
using SevenOClock.AuthAPI.Infrastructure.Redis;
using SevenOClock.AuthAPI.Infrastructure.Security;
using SevenOClock.AuthAPI.Infrastructure.Sms;
using StackExchange.Redis;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader());
});
// Serilog + Loki
builder.Host.UseSerilog((ctx, lc) => lc
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .WriteTo.GrafanaLoki(
        uri: ctx.Configuration["Loki:Uri"],
        labels: new List<LokiLabel>
        {
            new LokiLabel { Key = "app", Value = "AuthAPI" },
            new LokiLabel { Key = "env", Value = ctx.HostingEnvironment.EnvironmentName }
        }
    )
);

builder.Services.AddScoped<RequestOtp>();
builder.Services.AddScoped<VerifyOtpAndIssueToken>();

// PostgreSQL + Identity
builder.Services.AddDbContext<AuthDbContext>(opt =>
    opt.UseNpgsql(builder.Configuration.GetConnectionString("AuthDb")));
builder.Services.AddIdentityCore<AppUser>(o => { o.User.RequireUniqueEmail = false; })
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<AuthDbContext>();

// Redis
builder.Services.AddSingleton<IConnectionMultiplexer>(sp =>
    ConnectionMultiplexer.Connect(builder.Configuration.GetConnectionString("Redis")));
builder.Services.AddScoped<IOtpService, RedisOtpService>();

// RabbitMQ
builder.Services.AddSingleton<IMessageBus>(sp =>
{
    var config = sp.GetRequiredService<IConfiguration>();
    return new RabbitMqMessageBus(
        config["RabbitMQ:Host"],
        config["RabbitMQ:Exchange"]
    );
});



// JWT auth
builder.Services.AddScoped<ITokenService, JwtTokenService>();

// SMS sender (��������)
//if (builder.Environment.IsDevelopment())
//{
    builder.Services.AddScoped<ISmsSender, StubSmsSender>();
//}
//else
//{
//    builder.Services.AddHttpClient<ISmsSender, DevinoSmsSender>(client =>
//    {
//        client.BaseAddress = new Uri(builder.Configuration["Sms:BaseUrl"]!);
//    });
//}


builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();
app.UseCors("AllowAll");
// Configure the HTTP request pipeline.
//if (app.Environment.IsDevelopment())
//{


app.UseSwagger();
app.UseSwaggerUI();
//}
//app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();





