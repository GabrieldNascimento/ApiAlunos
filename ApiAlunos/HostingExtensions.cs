using ApiAlunos.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using ApiAlunos.Infrastructure.UnitOfWork;
using ApiAlunos.Infrastructure.Repositories;
using ApiAlunos.Middlewares.Exceptions;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using ApiAlunos.Models.Entities;
using ApiAlunos.Application.Services.Auth;
using Microsoft.OpenApi.Models;
using ApiAlunos.Options.Jwt;
using ApiAlunos.Options.Database;
using ApiAlunos.Authentication;
using Microsoft.AspNetCore.RateLimiting;
using Asp.Versioning;
using System.Threading.RateLimiting;
using System.Reflection;
using ApiAlunos.Application.Services.Auth.Interfaces;
using ApiAlunos.Application.Services.Students;
using ApiAlunos.Application.Services.Students.Interfaces;
using ApiAlunos.Application.Services.Cache.Interfaces;
using ApiAlunos.Application.Services.Cache;
using ApiAlunos.Options.Swagger;
using Swashbuckle.AspNetCore.SwaggerGen;
using Asp.Versioning.ApiExplorer;


namespace ApiAlunos
{
    /// <summary>
    /// Provides extension methods for configuring application services
    /// and the HTTP request pipeline.
    /// </summary>
    /// <remarks>
    /// Centralizes dependency injection, authentication, authorization,
    /// API versioning, rate limiting, Swagger configuration,
    /// and middleware registration.
    /// </remarks>
    public static class HostingExtensions
    {

        /// <summary>
        /// Registers application services, infrastructure components,
        /// authentication, authorization, versioning, rate limiting,
        /// and Swagger configuration.F
        /// </summary>
        /// <param name="builder">Web application builder instance.</param>
        /// <returns>The configured builder.</returns>

        public static WebApplicationBuilder ConfigureServices(this WebApplicationBuilder builder) {
            // Controllers & API
            builder.Services.AddControllers();
            builder.Services.AddEndpointsApiExplorer();

            // Swagger
            builder.Services.AddSwaggerGen(options =>
            {

                var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
                var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
                options.IncludeXmlComments(xmlPath);

                options.AddSecurityDefinition(
                    "Bearer",
                    new OpenApiSecurityScheme
                    {
                        Name = "Authorization",
                        Type = SecuritySchemeType.Http,
                        Scheme = "bearer",
                        BearerFormat = "JWT",
                        In = ParameterLocation.Header,
                        Description =
                            "Enter 'Bearer' [space] and then your token.\nExample: \"Bearer abc123xyz\""
                    }
                );

                options.AddSecurityRequirement(
                    new OpenApiSecurityRequirement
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
                    }
                );
            });

            // Options - Database
            builder.Services
                .AddOptions<DatabaseOptions>()
                .Bind(builder.Configuration.GetSection("Database"))
                .Validate(
                    o => !string.IsNullOrWhiteSpace(o.ConnectionString),
                    "Database:ConnectionString is not defined"
                );
            // .ValidateOnStart();

            // Options - JWT
            builder.Services
                .AddOptions<JwtOptions>()
                .Bind(builder.Configuration.GetSection(JwtOptions.SectionName))
                .Validate(
                    o =>
                        !string.IsNullOrWhiteSpace(o.SecretKey) &&
                        o.SecretKey.Length >= 32,
                    "JWT SecretKey must be at least 32 characters long"
                );
 

            // Database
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

            // Identity
            builder.Services
                .AddIdentity<ApplicationUser, IdentityRole>()
                .AddEntityFrameworkStores<AppDbContext>()
                .AddDefaultTokenProviders();

            var corsName = "DefaultCorsPolicy";

            builder.Services.AddCors(options =>
            {
                options.AddPolicy(name: corsName, policy =>
                {
                    policy
                        .WithOrigins("http://localhost:5173") 
                        .WithMethods("GET", "POST")
                        .AllowAnyHeader()
                        .AllowCredentials();
                });
            });

            // Authorization
            builder.Services.AddAuthorization(options =>
            {
                options.AddPolicy("StudentsRead", p =>
                    p.RequireClaim("permission", "students.read")
                );

                options.AddPolicy("StudentsCreate", p =>
                    p.RequireClaim("permission", "students.create")
                );

                options.AddPolicy("StudentsUpdate", p =>
                    p.RequireClaim("permission", "students.update")
                );

                options.AddPolicy("StudentsDelete", p =>
                    p.RequireClaim("permission", "students.delete")
                );

                options.AddPolicy("RolesCreate", policy =>
                policy.RequireClaim("permission", "roles.create"));

                options.AddPolicy("RolesAssign", policy =>
                    policy.RequireClaim("permission", "roles.assign"));

                options.AddPolicy("AuthRevoke", policy =>
                    policy.RequireClaim("permission", "auth.revoke"));

            });

            // Authentication
            // Authentication
            builder.Services
                .AddAuthentication(options =>
                {
                    options.DefaultAuthenticateScheme =
                        JwtBearerDefaults.AuthenticationScheme;
                    options.DefaultChallengeScheme =
                        JwtBearerDefaults.AuthenticationScheme;
                })
                .AddJwtBearer(options =>
                {
                    var jwtOptions = builder.Configuration
                        .GetSection(JwtOptions.SectionName)
                        .Get<JwtOptions>();

                    var key = new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes(jwtOptions.SecretKey)
                    );

                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,   
                        ValidateAudience = true, 
                        ValidateLifetime = true,
                        ValidateIssuerSigningKey = true,

                        ValidIssuer = jwtOptions.Issuer,    
                        ValidAudience = jwtOptions.Audience,

                        IssuerSigningKey = key,

                        RoleClaimType = "role",
                        NameClaimType = "unique_name",

                        ClockSkew = TimeSpan.FromMinutes(2)
                    };
                });


            //Rate Limiter
            builder.Services.AddRateLimiter(options =>
            {
                options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
              
                options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(context =>
                    RateLimitPartition.GetFixedWindowLimiter(
                        partitionKey: "global",
                        
                        factory: _ => new FixedWindowRateLimiterOptions {
                            PermitLimit = 1000,
                            Window = TimeSpan.FromMinutes(1),
                            QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                            QueueLimit = 0
                        }
                    )
                );

               
                options.AddPolicy("PerUser", context =>
                {
                    var key = context.User.Identity?.IsAuthenticated == true
                        ? context.User.Identity.Name!
                        : context.Connection.RemoteIpAddress!.ToString();

                    return RateLimitPartition.GetTokenBucketLimiter(
                        key,
                        _ => new TokenBucketRateLimiterOptions {
                            TokenLimit = 5,
                            TokensPerPeriod = 5,
                            ReplenishmentPeriod = TimeSpan.FromSeconds(10),
                            QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                            QueueLimit = 0,
                            AutoReplenishment = true
                        }
                    );
                });

                options.AddPolicy("AuthLimit", context =>
                {
                    var key = context.Connection.RemoteIpAddress!.ToString();

                    return RateLimitPartition.GetTokenBucketLimiter(
                        key,
                        _ => new TokenBucketRateLimiterOptions
                        {
                            TokenLimit = 3,
                            TokensPerPeriod = 3,
                            ReplenishmentPeriod = TimeSpan.FromSeconds(10),
                            QueueLimit = 0,
                            AutoReplenishment = true
                        }
                    );
                });
            });

            //Cache
            builder.Services.AddMemoryCache();

            //Versioning
            builder.Services.AddApiVersioning(versioningOptions => {

                versioningOptions.DefaultApiVersion = new ApiVersion(1.0);
                versioningOptions.AssumeDefaultVersionWhenUnspecified = false;
                versioningOptions.ReportApiVersions = true;
                versioningOptions.ApiVersionReader = ApiVersionReader
                .Combine(new UrlSegmentApiVersionReader());
            }).AddApiExplorer(explorerOptions => {

                explorerOptions.GroupNameFormat = "'v'VVV";
                explorerOptions.SubstituteApiVersionInUrl = true;

            });


            // Application services
            builder.Services.AddTransient<IConfigureOptions<SwaggerGenOptions>, ConfigureSwaggerOptions>();
            builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
            builder.Services.AddScoped<IStudentService, StudentsService>();
            builder.Services.AddScoped<IStudentRepository, StudentRepository>();
            builder.Services.AddScoped<ITokenService, TokenService>();
            builder.Services.AddScoped<ICacheService, MemoryCacheService>();

            builder.Services.AddScoped(
                typeof(IRepository<>),
                typeof(Repository<>)
            );

            return builder;
        }


        /// <summary>
        /// Configures the HTTP request pipeline and middleware components.
        /// </summary>
        /// <param name="app">Web application instance.</param>
        /// <returns>The configured application.</returns>

        public static WebApplication ConfigurePipeLine(this WebApplication app) {
            if (app.Environment.IsDevelopment()) {
                app.UseSwagger();
                app.UseSwaggerUI(options =>
                {
                    var provider = app.Services.GetRequiredService<IApiVersionDescriptionProvider>();

                    foreach (var description in provider.ApiVersionDescriptions) {
                        options.SwaggerEndpoint(
                            $"/swagger/{description.GroupName}/swagger.json",
                            description.GroupName.ToUpperInvariant());
                    }
                });

            }

            app.UseMiddleware<ExceptionHandlingMiddleware>();

            app.UseHttpsRedirection();

            app.UseCors("DefaultCorsPolicy");

            app.UseRateLimiter();

            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllers();

            return app;
        }

    }
}
