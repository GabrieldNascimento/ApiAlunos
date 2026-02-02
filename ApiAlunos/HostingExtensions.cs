using ApiAlunos.Context;
using ApiAlunos.Options;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using ApiAlunos.Infrastructure.UnitOfWork;
using ApiAlunos.Infrastructure.Repositories;
using ApiAlunos.Application.Services;
using ApiAlunos.Middlewares.Exceptions;
namespace ApiAlunos
{
    public static class HostingExtensions
    {
        public static WebApplicationBuilder ConfigureServices(this WebApplicationBuilder builder) {

            builder.Services.AddControllers();
        
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            builder.Services
                .AddOptions<DatabaseOptions>()
                .Bind(builder.Configuration.GetSection("Database"))
                .Validate(o => !string.IsNullOrWhiteSpace(o.ConnectionString),
                    "Database:ConnectionString não configurada")
                .ValidateOnStart();


            builder.Services.AddDbContext<AppDbContext>((sp, options) =>
            {
                var dbOptions = sp
                    .GetRequiredService<IOptions<DatabaseOptions>>()
                    .Value;

                options.UseMySql(
                    dbOptions.ConnectionString,
                    ServerVersion.AutoDetect(dbOptions.ConnectionString)
                );
            });

            builder.Services.AddAuthorization();
            builder.Services.AddAuthentication("Bearer").AddJwtBearer();

            builder.Services.AddScoped<IUnitOfWork,UnitOfWork>();
            builder.Services.AddScoped<IStudentService, StudentService>();
            builder.Services.AddScoped<IStudentRepository, StudentRepository>();
            builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));

            return builder;
        }

        public static WebApplication ConfigurePipeLine(this WebApplication app) {
            if (app.Environment.IsDevelopment()) {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseMiddleware<ExceptionHandlingMiddleware>();

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            return app;

        }
    }
}
