using Api.Middlewares;
using Application.Localization;
using Infrastructure;
using Infrastructure.Seed;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using PortalPanel.Api.Middlewares;

namespace Api.Extensions;

public static class WebApplicationExtensions
{
    /// <summary>Applies pending EF migrations, then seeds the database.</summary>
    public static async Task MigrateAndSeedDatabaseAsync(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();

        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        await context.Database.MigrateAsync();

        var seeder = scope.ServiceProvider.GetRequiredService<DatabaseSeeder>();
        await seeder.SeedAsync();
    }

    /// <summary>The HTTP request pipeline. Middleware order matters: keep it as is.</summary>
    public static WebApplication UseApiPipeline(this WebApplication app)
    {
        var isDevelopment = app.Environment.IsDevelopment();

        ValidationLocalization.Configure(app.Services.GetRequiredService<IStringLocalizer>());

        app.UseResponseCompression();

        // Last resort for unexpected exceptions only (GlobalExceptionHandler); expected failures are Results.
        app.UseExceptionHandler();
        app.UseHsts();
        app.UseHttpsRedirection();
        app.UseStaticFiles();
        app.UseRouting();
        app.UseCors(ServiceCollectionExtensions.FrontendCorsPolicy);
        // Before anything that writes a message, so it is in the request's language.
        app.UseRequestLocalization();

        if (isDevelopment)
            app.UseSwaggerDocs();

        app.UseDefaultFiles();
        app.UseAuthentication();
        app.UseClientInfo();
        app.TokenValidationMiddleware();
        app.UseQueryEngine();
        app.UseAuthorization();

        return app;
    }

    public static WebApplication MapApiEndpoints(this WebApplication app)
    {
        app.MapControllers();

        if (app.Environment.IsDevelopment())
            app.MapApiReference();

        return app;
    }
}
