using Microsoft.OpenApi.Models;
using ExaminationSystem.Infrastructure.Persistence;
using ExaminationSystem.Api.Filters;
using ExaminationSystem.Application.Abstractions;
using ExaminationSystem.Application.Options;
using ExaminationSystem.Api.Mapping;
using ExaminationSystem.Infrastructure.Security;
using ExaminationSystem.Infrastructure.Repositories;
using ExaminationSystem.Application.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Configuration;

namespace ExaminationSystem.Api
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddControllers();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen(options => options.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "ExaminationSystem",
                Version = "1.0"
            }));

            builder.Services.AddAutoMapper(typeof(MappingHelper).Assembly);

            var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Connection string 'DefaultConnection' is not configured.");

            var databaseProvider = builder.Configuration["Database:Provider"] ?? "SqlServer";
            var useSqlite = string.Equals(databaseProvider, "Sqlite", StringComparison.OrdinalIgnoreCase);

            builder.Services.AddDbContext<Context>(options =>
            {
                if (useSqlite)
                {
                    var databasePath = builder.Configuration["Database:SqlitePath"] ?? "App_Data/examination.db";
                    var fullPath = Path.GetFullPath(databasePath);
                    Directory.CreateDirectory(Path.GetDirectoryName(fullPath)!);
                    options.UseSqlite($"Data Source={fullPath}");
                }
                else
                {
                    options.UseSqlServer(connectionString);
                }

                options.UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking);
            });

            var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>()
                ?? new[] { "http://localhost:5173" };

            builder.Services.AddCors(options => options.AddPolicy("frontend", policy => policy
                .WithOrigins(allowedOrigins)
                .AllowAnyHeader()
                .AllowAnyMethod()));

            RegisterRepositories(builder.Services);
            RegisterServices(builder.Services);

            var jwtOptions = builder.Configuration.GetSection(JwtOptions.SectionName).Get<JwtOptions>() ?? new JwtOptions();
            var generatedDevelopmentKey = false;

            if (string.IsNullOrWhiteSpace(jwtOptions.Key))
            {
                if (!builder.Environment.IsDevelopment())
                {
                    throw new InvalidOperationException(
                        "The JWT signing key is not configured. Set the JWT__Key environment variable before starting outside development.");
                }

                // Development convenience only: a random key per process, so no signing key ever lives in the repository.
                jwtOptions.Key = Convert.ToBase64String(RandomNumberGenerator.GetBytes(48));
                generatedDevelopmentKey = true;
            }

            if (Encoding.ASCII.GetByteCount(jwtOptions.Key) < 32)
            {
                throw new InvalidOperationException("The JWT signing key must be at least 32 characters long.");
            }

            builder.Services.AddSingleton(jwtOptions);
            builder.Services.AddSingleton<ITokenGenerator, JwtTokenGenerator>();
            builder.Services.AddSingleton<IPasswordService, PasswordService>();

            var signingKey = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(jwtOptions.Key));
            builder.Services
                .AddAuthentication(options => options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(options =>
                {
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        IssuerSigningKey = signingKey,
                        ValidIssuer = jwtOptions.Issuer,
                        ValidAudience = jwtOptions.Audience,
                        ValidateIssuer = true,
                        ValidateAudience = true,
                        ValidateLifetime = true,
                        ValidateIssuerSigningKey = true
                    };
                });

            builder.Services.AddAuthorization();

            var app = builder.Build();

            if (generatedDevelopmentKey)
            {
                app.Logger.LogWarning(
                    "No JWT signing key is configured. A random development key was generated for this process, so issued tokens expire when the API restarts.");
            }

            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            // Development only: create the local schema and the demo accounts. A Production start
            // never creates demo users, and no default admin password exists in configuration.
            if (app.Environment.IsDevelopment() && useSqlite)
            {
                using var scope = app.Services.CreateScope();
                var context = scope.ServiceProvider.GetRequiredService<Context>();
                await context.Database.EnsureCreatedAsync();
                var passwordService = scope.ServiceProvider.GetRequiredService<IPasswordService>();
                await DevelopmentSeeder.SeedAsync(context, passwordService);
            }

            app.UseCors("frontend");

            app.UseHttpsRedirection();

            app.UseMiddleware<GlobalErrorHandlerMiddleware>();
            app.UseMiddleware<TransactionMiddleware>();

            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllers();

            await app.RunAsync();
        }

        private static void RegisterRepositories(IServiceCollection services)
        {
            services.AddScoped(typeof(IGeneralRepository<>), typeof(GeneralRepository<>));

            services.AddScoped<IChoiceRepository, ChoiceRepository>();
            services.AddScoped<ICourseRepository, CourseRepository>();
            services.AddScoped<IExamRepository, ExamRepository>();
            services.AddScoped<IExamQuestionRepository, ExamQuestionRepository>();
            services.AddScoped<IInstructorRepository, InstructorRepository>();
            services.AddScoped<IQuestionRepository, QuestionRepository>();
            services.AddScoped<IRoleFeatureRepository, RoleFeatureRepository>();
            services.AddScoped<IStudentAnswerRepository, StudentAnswerRepository>();
            services.AddScoped<IStudentCourseRepository, StudentCourseRepository>();
            services.AddScoped<IStudentExamRepository, StudentExamRepository>();
            services.AddScoped<IStudentRepository, StudentRepository>();
        }

        private static void RegisterServices(IServiceCollection services)
        {
            services.AddScoped<IAuthenticationService, AuthenticationService>();
            services.AddScoped<IChoiceService, ChoiceService>();
            services.AddScoped<ICourseService, CourseService>();
            services.AddScoped<IExamService, ExamService>();
            services.AddScoped<IInstructorService, InstructorService>();
            services.AddScoped<IQuestionService, QuestionService>();
            services.AddScoped<IRoleFeatureService, RoleFeatureService>();
            services.AddScoped<IStudentService, StudentService>();

            services.AddScoped<GlobalErrorHandlerMiddleware>();
            services.AddScoped<TransactionMiddleware>();
        }
    }
}
