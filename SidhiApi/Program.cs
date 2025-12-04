using AutoMapper;
using Microsoft.OpenApi.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.IdentityModel.Tokens;
using MongoDB.Driver;
using Serilog;
using SidhiApi.Mappings;
using SidhiApi.Middlewares;
using SidhiApi.Services;
using SidhiApi.Services.Interfaces;
using System.Text;
using System.Threading.RateLimiting;

// this is the main entry point of the application
var builder = WebApplication.CreateBuilder(args);

//1. Configure Serilog Logging
var generalLogFile = $"logs/all-logs-{DateTime.Now:yyyy-MM-dd}.txt";
var auditLogFile = $"logs/audit-logs-{DateTime.Now:yyyy-MM-dd}.txt";

Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Debug()
    // General application logs
    .WriteTo.File(
        generalLogFile,
        outputTemplate: "[{Timestamp:yyyy-MM-dd HH:mm:ss}] [{Level:u3}] {Message:lj}{NewLine}{Exception}")
    // Audit logs (login, delete, update actions)
    .WriteTo.Logger(lc => lc
        .Filter.ByIncludingOnly(e => e.Properties.ContainsKey("Audit"))
        .WriteTo.File(auditLogFile,
            outputTemplate: "[{Timestamp:yyyy-MM-dd HH:mm:ss}] [{Level:u3}] {Message:lj}{NewLine}{Exception}"))
    // Console output for development
    .WriteTo.Console()
    .CreateLogger();

builder.Host.UseSerilog();


// 2. Add Core Services

builder.Services.AddControllers();
//Discover API endpoints for Swagger
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Sidhi API",
        Version = "v1",
        Description = "API documentation with JWT authentication support"
    });

    // Add JWT Bearer Authentication
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter 'Bearer' followed by your JWT token.\r\nExample: \"Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...\""
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});


// 3. Configure CORS
//CORS FULLFORM Cross-Origin Resource Sharing
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngularApp", policy =>
    {
        policy.WithOrigins("http://localhost:4200")
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});


// 4. Register Application Services & DI

//It creates  A Mongodb client which is useful for talking to Direct DB.
//It was created, by reading the connection string from appsettings.json
builder.Services.AddSingleton<IMongoClient>(sp =>
    new MongoClient(builder.Configuration.GetValue<string>("Mongo:ConnectionString") ?? "mongodb://localhost:27017"));

// MongoDB service
//in the services whenever Imongodbservice is called this helps to call mongodbservice
builder.Services.AddScoped<IMongoDbService, MongoDbService>();

//AutoMapper Configuration
builder.Services.AddAutoMapper(typeof(Program));

builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());

//Scope Secified
//Business services
builder.Services.AddSingleton<JwtService>();
builder.Services.AddSingleton<AuditService>();
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<IEmailService, MailKitEmailService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IPasswordResetService, PasswordResetService>();
builder.Services.AddScoped<IRegisterService, RegisterService>();
builder.Services.AddScoped<IDashboardService, DashboardService>();

builder.Services.AddHttpContextAccessor(); // for current user context

builder.Services.AddScoped<IAuthService, AuthService>();

// Background hosted service
builder.Services.AddHostedService<TokenPruneHostedService>();

// 5. Configure Rate Limiting
//we use this rate limiting to protect APIs
builder.Services.AddRateLimiter(options =>
{
    // Limit password reset requests per IP: 5 per hour
    options.AddPolicy("ResetPolicy", context =>
        RateLimitPartition.GetFixedWindowLimiter(
            partitionKey: context.Connection.RemoteIpAddress?.ToString() ?? "anonymous",
            factory: _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 5,
                Window = TimeSpan.FromHours(1),
                QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                QueueLimit = 0
            }));

    // Limit OTP verification attempts per IP: 10 per 15 minutes
    options.AddPolicy("VerifyPolicy", context =>
        RateLimitPartition.GetFixedWindowLimiter(
            partitionKey: context.Connection.RemoteIpAddress?.ToString() ?? "anonymous",
            factory: _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 10,
                Window = TimeSpan.FromMinutes(15),
                QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                QueueLimit = 0
            }));
    // Custom response for rejected requests
    options.OnRejected = (context, token) =>
    {
        // Set 429 status code for rate-limited responses

        context.HttpContext.Response.StatusCode = 429; // Too Many Requests
        return new ValueTask();
    };
});


// 6. Configure JWT Authentication
// Read JWT settings from configuration(appsettings.json)
var jwtKey = builder.Configuration["Jwt:Key"];
if (string.IsNullOrWhiteSpace(jwtKey))
{
    throw new InvalidOperationException("Configuration error: missing 'Jwt:Key'.");
}
// Configure authentication to use JWT Bearer tokens
builder.Services.AddAuthentication(options =>
{
    // Set default authentication scheme to JWT Bearer
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
// Configure JWT Bearer options
.AddJwtBearer(options =>
{
    // Set token validation parameters
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidAudience = builder.Configuration["Jwt:Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
    };
});


// 7. Build the App

var app = builder.Build();


// 8. Configure Middleware

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("AllowAngularApp");

//Verify the authentication of the user
app.UseAuthentication();
//Authorize the user to access the resource
app.UseAuthorization();

// Global exception handler
app.UseMiddleware<GlobalExceptionMiddleware>();

// Serilog request logging
app.UseSerilogRequestLogging();

// Map controllers
//whenever a request comes it maps to the respective controller
app.MapControllers();


// 9. Create MongoDB Indexes at Startup

try
{
    using var scope = app.Services.CreateScope();
    var client = scope.ServiceProvider.GetRequiredService<IMongoClient>();
    var db = client.GetDatabase(builder.Configuration["Mongo:Database"] ?? "ProductDB");

    // Users.Email unique index
    var users = db.GetCollection<SidhiApi.Models.User>("Users");
    var userIndex = new CreateIndexModel<SidhiApi.Models.User>(
        Builders<SidhiApi.Models.User>.IndexKeys.Ascending(u => u.Email),
        new CreateIndexOptions { Unique = true });
    users.Indexes.CreateOne(userIndex);

    // Products.ProductCode unique index
    var products = db.GetCollection<SidhiApi.Models.Product>("Products");
    var productIndex = new CreateIndexModel<SidhiApi.Models.Product>(
        Builders<SidhiApi.Models.Product>.IndexKeys.Ascending(p => p.ProductCode),
        new CreateIndexOptions { Unique = true });
    products.Indexes.CreateOne(productIndex);
}
catch (Exception ex)
{
    Console.WriteLine($"Warning: index creation failed at startup: {ex.Message}");
}

// 10. Run the App

app.Run();
