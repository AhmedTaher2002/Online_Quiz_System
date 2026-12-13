using ExaminationSystem.Data;
using ExaminationSystem.Filters;
using ExaminationSystem.Helper;
using ExaminationSystem.Repositories;
using ExaminationSystem.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace ExaminationSystem
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddControllers();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            builder.Services.AddAutoMapper(typeof(MappingHelper).Assembly);

            var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Connection string 'DefaultConnection' is not configured.");

            builder.Services.AddDbContext<Context>(options => options
                .UseSqlServer(connectionString)
                .UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking));

            RegisterRepositories(builder.Services);
            RegisterServices(builder.Services);

            var key = Encoding.ASCII.GetBytes(Constants.SecretKey);
            builder.Services
                .AddAuthentication(options => options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(options =>
                {
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        IssuerSigningKey = new SymmetricSecurityKey(key),
                        ValidIssuer = "ExaminationSystem_Issuer",
                        ValidAudience = "Front_ExaminationSystem",
                        ValidateIssuer = true,
                        ValidateAudience = true,
                        ValidateLifetime = true,
                        ValidateIssuerSigningKey = true
                    };
                });

            builder.Services.AddAuthorization();

            var app = builder.Build();

            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseMiddleware<GlobalErrorHandlerMiddleware>();
            app.UseMiddleware<TransactionMiddleware>();

            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }

        private static void RegisterRepositories(IServiceCollection services)
        {
            services.AddScoped(typeof(IGeneralRepository<>), typeof(GeneralRepository<>));

            services.AddScoped<ChoiceRepository>();
            services.AddScoped<CourseRepository>();
            services.AddScoped<ExamRepository>();
            services.AddScoped<ExamQuestionRepository>();
            services.AddScoped<InstructorRepository>();
            services.AddScoped<QuestionRepository>();
            services.AddScoped<RoleFeatureRepository>();
            services.AddScoped<StudentAnswerRepository>();
            services.AddScoped<StudentCourseRepository>();
            services.AddScoped<StudentExamRepository>();
            services.AddScoped<StudentRepository>();
        }

        private static void RegisterServices(IServiceCollection services)
        {
            services.AddScoped<AuthenticationService>();
            services.AddScoped<ChoiceService>();
            services.AddScoped<CourseService>();
            services.AddScoped<ExamService>();
            services.AddScoped<InstructorService>();
            services.AddScoped<QuestionService>();
            services.AddScoped<RoleFeatureService>();
            services.AddScoped<StudentService>();

            services.AddScoped<GlobalErrorHandlerMiddleware>();
            services.AddScoped<TransactionMiddleware>();
        }
    }
}
