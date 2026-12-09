using System.Text;
using Api.Middlewares;
using Api.Results;
using Application;
using Application.Behaviors;
using Application.Common.Results;
using Application.Configs;
using Application.Localization;
using FluentValidation;
using Infrastructure;
using Infrastructure.Localization;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using Microsoft.IdentityModel.Tokens;
using PortalPanel.Application.Requests;

namespace Api.Extensions;

public static class ServiceCollectionExtensions
{
    public const string FrontendCorsPolicy = "AllowFront";

    /// <summary>Registers everything the API needs. Called once from Program.cs.</summary>
    public static IServiceCollection AddApiServices(this IServiceCollection services, IConfiguration configuration)
    {
        services
            .AddFrontendCors()
            .AddDatabase(configuration)
            .AddJwtAuthentication(configuration);

        services.AddMediatR(cfg =>
        {
            cfg.RegisterServicesFromAssemblyContaining<LoginCommandValidator>();
            // Validation runs in the MediatR pipeline and returns a failed Result; nothing is thrown.
            cfg.AddOpenBehavior(typeof(ValidationBehavior<,>));
        });
        services.AddApplication();
        services.AddInfrastructure();
        services.AddHttpContextAccessor();
        services.AddScoped<ClientInfo>();
        services.AddValidatorsFromAssemblyContaining<LoginCommandValidator>();

        services.AddRequestCultures();
        services.AddExceptionHandler<GlobalExceptionHandler>();
        services.AddProblemDetails();

        services.AddApiControllers();
        services.AddSwaggerDocs();

        services.Configure<SystemUserSettings>(
            configuration.GetSection(SystemUserSettings.SectionName));

        services.AddResponseCompression();

        return services;
    }

    public static IServiceCollection AddFrontendCors(this IServiceCollection services)
    {
        services.AddCors(options =>
        {
            options.AddPolicy(FrontendCorsPolicy, policy =>
            {
                policy.WithOrigins("http://localhost:5173")
                    .AllowAnyHeader()
                    .AllowAnyMethod();
            });
        });

        return services;
    }

    public static IServiceCollection AddDatabase(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection");

        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseMySql(
                connectionString,
                ServerVersion.AutoDetect(connectionString),
                b => b.MigrationsAssembly("Infrastructure")));

        return services;
    }

    public static IServiceCollection AddJwtAuthentication(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = configuration["JwtSettings:Issuer"],
                    ValidAudience = configuration["JwtSettings:Audience"],
                    IssuerSigningKey = new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes(configuration["JwtSettings:Secret"]!))
                };
            });

        return services;
    }

    /// <summary>
    /// Request culture comes from ?culture=ar, then the Accept-Language header; default en.
    /// Supported cultures are the translation files that exist (Infrastructure/Resources/Localization).
    /// </summary>
    public static IServiceCollection AddRequestCultures(this IServiceCollection services)
    {
        services.AddOptions<RequestLocalizationOptions>()
            .Configure<JsonStringLocalizer>((options, localizer) =>
            {
                var cultures = localizer.AvailableCultures.ToArray();
                options.SetDefaultCulture(JsonStringLocalizer.DefaultCulture)
                    .AddSupportedCultures(cultures)
                    .AddSupportedUICultures(cultures);
                options.ApplyCurrentCultureToResponseHeaders = true;
                options.RequestCultureProviders =
                [
                    new QueryStringRequestCultureProvider(),
                    new AcceptLanguageHeaderRequestCultureProvider()
                ];
            });

        return services;
    }

    /// <summary>
    /// Controllers require an authenticated user by default. Model-binding failures (malformed JSON,
    /// wrong types, missing body) return the same translated <see cref="ApiErrorResponse"/> as every other error.
    /// </summary>
    public static IServiceCollection AddApiControllers(this IServiceCollection services)
    {
        services.AddControllers(options =>
        {
            var policy = new AuthorizationPolicyBuilder()
                .RequireAuthenticatedUser()
                .Build();
            options.Filters.Add(new AuthorizeFilter(policy));
        }).ConfigureApiBehaviorOptions(options =>
        {
            options.InvalidModelStateResponseFactory = context =>
            {
                var localizer = context.HttpContext.RequestServices.GetRequiredService<IStringLocalizer>();
                string invalidValue = localizer[MessageKeys.Common.InvalidValue];

                // The framework's own messages are English-only (and can leak parser details),
                // so each invalid field gets the translated generic message instead.
                var fieldErrors = context.ModelState
                    .Where(entry => entry.Value is { Errors.Count: > 0 })
                    .ToDictionary(entry => entry.Key, _ => new[] { invalidValue });

                return Error.Validation(localizer[MessageKeys.Common.InvalidRequest], fieldErrors).ToActionResult();
            };
        });

        return services;
    }
}
