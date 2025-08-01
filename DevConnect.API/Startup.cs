using DevConnect.Application.Services;
using DevConnect.Infrastructure.Repositories;
using DevConnect.Persistence.DbContext;
using Microsoft.EntityFrameworkCore;

namespace DevConnect.API
{
    /// <summary>
    /// Startup class for configuring services and middleware (Legacy .NET Core approach)
    /// This demonstrates the traditional Startup class pattern used in .NET Core 3.1 and earlier
    /// Note: .NET 6+ uses minimal hosting model in Program.cs, but this shows the classic approach
    /// 
    /// This class demonstrates:
    /// - Service configuration with dependency injection
    /// - Middleware pipeline configuration
    /// - Environment-specific configurations
    /// - Database context setup
    /// - CORS and API documentation setup
    /// </summary>
    public class Startup
    {
        /// <summary>
        /// Application configuration
        /// </summary>
        public IConfiguration Configuration { get; }

        /// <summary>
        /// Constructor with configuration injection
        /// </summary>
        /// <param name="configuration">Application configuration</param>
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        /// <summary>
        /// Configures application services
        /// This method gets called by the runtime. Use this method to add services to the container.
        /// Demonstrates comprehensive service registration patterns
        /// </summary>
        /// <param name="services">Service collection for dependency injection</param>
        public void ConfigureServices(IServiceCollection services)
        {
            // Database Configuration
            services.AddDbContext<AppDbContext>(options =>
            {
                var connectionString = Configuration.GetConnectionString("DefaultConnection");
                options.UseSqlServer(connectionString);
            });

            // Repository Registration
            // Demonstrates repository pattern with interface registration
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IPostRepository, PostRepository>();

            // Service Registration
            // Demonstrates service layer pattern registration
            services.AddScoped<IUserService, UserService>();

            // Controller Configuration
            services.AddControllers()
                .AddJsonOptions(options =>
                {
                    // Configure JSON serialization
                    options.JsonSerializerOptions.PropertyNamingPolicy = null;
                    options.JsonSerializerOptions.WriteIndented = true;
                });

            // API Documentation
            services.AddEndpointsApiExplorer();
            services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
                {
                    Title = "DevConnect API",
                    Version = "v1",
                    Description = "A comprehensive social media platform API"
                });
            });

            // CORS Configuration
            services.AddCors(options =>
            {
                options.AddPolicy("AllowedOrigins", builder =>
                {
                    builder.WithOrigins("http://localhost:3000", "http://localhost:4200")
                           .AllowAnyMethod()
                           .AllowAnyHeader()
                           .AllowCredentials();
                });
            });

            // Additional Services
            services.AddMemoryCache();
            services.AddHttpContextAccessor();
            services.AddHealthChecks();
        }

        /// <summary>
        /// Configures the HTTP request pipeline
        /// This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        /// Demonstrates middleware pipeline configuration
        /// </summary>
        /// <param name="app">Application builder</param>
        /// <param name="env">Web host environment</param>
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            // Development-specific middleware
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
                app.UseSwagger();
                app.UseSwaggerUI(c =>
                {
                    c.SwaggerEndpoint("/swagger/v1/swagger.json", "DevConnect API v1");
                    c.RoutePrefix = string.Empty;
                });
            }
            else
            {
                // Production error handling
                app.UseExceptionHandler("/Error");
                app.UseHttpsRedirection();
            }

            // Middleware pipeline configuration
            // Order matters - middleware executes in the order they are added
            app.UseRouting();
            app.UseCors("AllowedOrigins");
            
            // Authentication and authorization would go here
            // app.UseAuthentication();
            // app.UseAuthorization();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
                endpoints.MapHealthChecks("/health");
            });
        }
    }
}