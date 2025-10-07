using System.Threading.RateLimiting;
using Hangfire;
using Hangfire.PostgreSql;
using MediaUploadApp.Api.Middlewares;
using MediaUploadApp.Data.Data;
using MediaUploadApp.Data.Interfaces;
using MediaUploadApp.Data.Repositories;
using MediaUploadApp.Services.BackgroundJobs;
using MediaUploadApp.Services.Interfaces;
using MediaUploadApp.Services.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

/* 1. ---------------------------Registering DbContext ------------------------*/
builder.Services.AddDbContext<MediaFileDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

/* 2. ---------------------------Registering Repository In D I -----------------*/
builder.Services.AddScoped<IMediaFileRepository, MediaFileRepository>();
builder.Services.AddScoped<IImageService, ImageService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<EmailJob>();

/* 3. ---------------------------Registering Controllers ------------------------*/
builder.Services.AddControllers();

/* 4. ------------Registers Swagger/OpenAPI generator for interactive API documentation and testing.------ */  
builder.Services.AddSwaggerGen();

/* 5. --------Adds support for endpoint discovery, so tools like Swagger,Postman can explore API endpoints.-------------*/
builder.Services.AddEndpointsApiExplorer();

/* 6. ---------------------------Configure Serilog ------------------------*/
Log.Logger = new LoggerConfiguration()
.WriteTo.File("logs/log.text", rollingInterval: RollingInterval.Day) // daily log file
.WriteTo.Console()
.CreateLogger();
builder.Host.UseSerilog(); //use serilog as the logging provider

/* 7. ------------------ Registering API Versioning -----------------------------*/
builder.Services.AddApiVersioning(options =>
{
    // Assume default version when client does not specify
    options.AssumeDefaultVersionWhenUnspecified = true;

    // Set the default version
    options.DefaultApiVersion = new ApiVersion(1, 0);

    // Report supported versions in response headers
    options.ReportApiVersions = true;
});
/* 8. ------------------ Registering AutoMapper -----------------------------*/

builder.Services.AddAutoMapper(typeof(Program));

/* 9. ------------------ Rate Limiting & Throttling -----------------------------*/
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = 429;
    options.AddFixedWindowLimiter("fixed", opt =>
    {
        opt.Window = TimeSpan.FromMinutes(1);
        opt.PermitLimit = 1; //Max 1 request per minute so i can really see the effect
        opt.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
        opt.QueueLimit = 0; //setting this to 0 for testing purpose also
     });
 });

/* 10. ------------------ Response Caching -----------------------------*/
builder.Services.AddResponseCaching(); //Registers the response caching service

/* 11. ------------------ Distributed Caching(Redis) -----------------------------*/
builder.Services.AddStackExchangeRedisCache(options =>
{
    options.Configuration = builder.Configuration.GetConnectionString("Redis");
    options.InstanceName = "MediaUploadApp_";
});

/* 12. ------------------ BackgroundProcesses(HangFire) -----------------------------*/
builder.Services.AddHangfire(config => config.UsePostgreSqlStorage(options =>
{
    options.UseNpgsqlConnection(builder.Configuration.GetConnectionString("DefaultConnection"));
}));
builder.Services.AddHangfireServer();





/*********************************************************************************************************************************************/
// Building the app
var app = builder.Build();

// A. Enable Swagger & SwaggerUI only in Development environment
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    app.UseDeveloperExceptionPage(); // help me see errors
}

// B. Enforce HTTPS
app.UseHttpsRedirection();

// C. Registering ErrorHandlingMiddleware(Custom Middleware)
app.UseMiddleware<ErrorHandlingMiddleware>();

// D. 
app.UseRateLimiter();

// E. Enables the response caching middleware in the request pipeline
app.UseResponseCaching(); 


// Controllers
app.MapControllers().RequireRateLimiting("fixed");


app.Run();


