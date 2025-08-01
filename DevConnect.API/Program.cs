using DevConnect.Application.Services;
using DevConnect.Infrastructure.Repositories;
using DevConnect.Persistence.DbContext;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;

namespace DevConnect.API
{
    /// <summary>
    /// Main entry point for the DevConnect API application
    /// This demonstrates:
    /// - .NET 6+ minimal hosting model
    /// - Dependency injection configuration
    /// - Service registration patterns
    /// - Database context setup
    /// - Middleware configuration
    /// - CORS configuration
    /// - API documentation with Swagger
    /// - Logging configuration
    /// </summary>
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Configure logging
            builder.Logging.ClearProviders();
            builder.Logging.AddConsole();
            builder.Logging.AddDebug();

            // Add services to the container
            ConfigureServices(builder.Services, builder.Configuration);

            var app = builder.Build();

            // Configure the HTTP request pipeline
            ConfigureApp(app);

            app.Run();
        }

        /// <summary>
        /// Configures application services
        /// Demonstrates comprehensive service registration
        /// </summary>
        /// <param name="services">Service collection</param>
        /// <param name="configuration">Application configuration</param>
        private static void ConfigureServices(IServiceCollection services, IConfiguration configuration)
        {
            // Add Entity Framework DbContext
            services.AddDbContext<AppDbContext>(options =>
            {
                // Use In-Memory database for development/testing
                // This avoids the need for SQL Server installation
                options.UseInMemoryDatabase("DevConnectDb");

                // Enable sensitive data logging in development
                if (configuration.GetValue<bool>("Logging:EnableSensitiveDataLogging"))
                {
                    options.EnableSensitiveDataLogging();
                }
            });

            // Register repositories
            // Demonstrates repository pattern registration
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IPostRepository, PostRepository>();

            // Register application services
            // Demonstrates service layer registration
            services.AddScoped<IUserService, UserService>();

            // Add controllers with API behavior options
            services.AddControllers(options =>
            {
                // Configure model binding and validation
                options.SuppressAsyncSuffixInActionNames = false;
            })
            .AddJsonOptions(options =>
            {
                // Configure JSON serialization
                options.JsonSerializerOptions.PropertyNamingPolicy = null; // Use PascalCase
                options.JsonSerializerOptions.WriteIndented = true;
                options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
                options.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
            });

            // Add API Explorer for Swagger
            services.AddEndpointsApiExplorer();

            // Add Swagger/OpenAPI documentation
            services.AddSwaggerGen(options =>
            {
                options.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
                {
                    Title = "DevConnect API",
                    Version = "v1",
                    Description = "A comprehensive .NET Core Web API demonstrating best practices for social media platform development",
                    Contact = new Microsoft.OpenApi.Models.OpenApiContact
                    {
                        Name = "DevConnect Team",
                        Email = "contact@devconnect.com",
                        Url = new Uri("https://github.com/devconnect/api")
                    }
                });

                // Include XML comments for better documentation
                var xmlFile = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
                var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
                if (File.Exists(xmlPath))
                {
                    options.IncludeXmlComments(xmlPath);
                }
            });

            // Add CORS policy
            services.AddCors(options =>
            {
                options.AddPolicy("AllowedOrigins", policy =>
                {
                    policy.WithOrigins(
                        "http://localhost:3000",  // React development server
                        "http://localhost:4200",  // Angular development server
                        "http://localhost:5173"   // Vite development server
                    )
                    .AllowAnyMethod()
                    .AllowAnyHeader()
                    .AllowCredentials();
                });

                options.AddPolicy("AllowAll", policy =>
                {
                    policy.AllowAnyOrigin()
                          .AllowAnyMethod()
                          .AllowAnyHeader();
                });
            });

            // Add health checks
            services.AddHealthChecks()
                .AddDbContextCheck<AppDbContext>("database");

            // Add memory caching
            services.AddMemoryCache();

            // Add HTTP context accessor for accessing HTTP context in services
            services.AddHttpContextAccessor();

            // Configure API versioning (if needed)
            // services.AddApiVersioning();

            // Add authentication and authorization (if needed)
            // services.AddAuthentication();
            // services.AddAuthorization();
        }

        /// <summary>
        /// Configures the application pipeline
        /// Demonstrates middleware configuration and ordering
        /// </summary>
        /// <param name="app">Web application</param>
        private static void ConfigureApp(WebApplication app)
        {
            // Configure middleware pipeline
            // Order is important - middleware executes in the order added

            // Development-specific middleware
            if (app.Environment.IsDevelopment())
            {
                // Enable Swagger in development
                app.UseSwagger();
                app.UseSwaggerUI(options =>
                {
                    options.SwaggerEndpoint("/swagger/v1/swagger.json", "DevConnect API v1");
                    options.RoutePrefix = string.Empty; // Serve Swagger UI at root
                    options.DocumentTitle = "DevConnect API Documentation";
                });

                // Show detailed error pages in development
                app.UseDeveloperExceptionPage();
            }
            else
            {
                // Production error handling
                app.UseExceptionHandler("/Error");
                
                // Use HTTPS redirection in production
                app.UseHttpsRedirection();
            }

            // Security headers middleware
            app.Use(async (context, next) =>
            {
                context.Response.Headers.Add("X-Content-Type-Options", "nosniff");
                context.Response.Headers.Add("X-Frame-Options", "DENY");
                context.Response.Headers.Add("X-XSS-Protection", "1; mode=block");
                context.Response.Headers.Add("Referrer-Policy", "strict-origin-when-cross-origin");
                await next();
            });

            // Enable CORS
            app.UseCors(app.Environment.IsDevelopment() ? "AllowedOrigins" : "AllowAll");

            // Enable routing
            app.UseRouting();

            // Authentication and Authorization (if configured)
            // app.UseAuthentication();
            // app.UseAuthorization();

            // Request logging middleware
            app.Use(async (context, next) =>
            {
                var logger = context.RequestServices.GetRequiredService<ILogger<Program>>();
                logger.LogInformation("Processing request: {Method} {Path}", 
                    context.Request.Method, context.Request.Path);
                
                await next();
                
                logger.LogInformation("Completed request: {Method} {Path} - Status: {StatusCode}", 
                    context.Request.Method, context.Request.Path, context.Response.StatusCode);
            });

            // Map controllers
            app.MapControllers();

            // Map health checks
            app.MapHealthChecks("/health");

            // Add a simple root endpoint
            app.MapGet("/", () => new
            {
                Message = "Welcome to DevConnect API",
                Version = "1.0.0",
                Environment = app.Environment.EnvironmentName,
                Timestamp = DateTime.UtcNow,
                Documentation = "/swagger"
            });

            // Initialize database
            InitializeDatabase(app);
        }

        /// <summary>
        /// Initializes the database
        /// Demonstrates database initialization and migration
        /// </summary>
        /// <param name="app">Web application</param>
        private static void InitializeDatabase(WebApplication app)
        {
            using var scope = app.Services.CreateScope();
            var services = scope.ServiceProvider;
            var logger = services.GetRequiredService<ILogger<Program>>();

            try
            {
                var context = services.GetRequiredService<AppDbContext>();
                
                // Ensure database is created and migrations are applied
                logger.LogInformation("Initializing database...");
                context.Database.EnsureCreated();
                
                // Alternatively, you can use migrations:
                // context.Database.Migrate();
                
                logger.LogInformation("Database initialized successfully");
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "An error occurred while initializing the database");
                
                // In production, you might want to fail fast if database initialization fails
                if (!app.Environment.IsDevelopment())
                {
                    throw;
                }
            }
        }
    }
}