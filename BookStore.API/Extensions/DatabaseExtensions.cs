using BookStore.API.Data;
using Microsoft.EntityFrameworkCore;

namespace BookStore.API.Extensions;

public static class DatabaseExtensions
{
    // المكان الوحيد اللي بيختار الـ Database Provider. لو هتبدّل الـ DB بعدين، هتعدل هنا (ومعاه الـ Migrations)
    public static IServiceCollection AddAppDatabase(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException(
                "ConnectionStrings:DefaultConnection is not configured. Set it via User Secrets or the ConnectionStrings__DefaultConnection environment variable.");

        services.AddDbContext<AppDbContext>(options => options.UseSqlServer(connectionString));
        return services;
    }

    // بيطبّق الـ Migrations عند التشغيل لو Database:MigrateOnStartup = true (مفيد في Docker والبيئات التجريبية)
    public static async Task ApplyMigrationsIfEnabledAsync(this WebApplication app)
    {
        if (!app.Configuration.GetValue<bool>("Database:MigrateOnStartup"))
            return;

        using var scope = app.Services.CreateScope();
        var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("Database");
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        logger.LogInformation("Applying database migrations...");
        await db.Database.MigrateAsync();
        logger.LogInformation("Database is up to date.");
    }

    // فشل سريع وواضح بدل خطأ غامض أول ما حد يعمل Login
    public static void ValidateJwtConfiguration(this IConfiguration configuration)
    {
        var key = configuration["JwtSettings:Key"];
        if (string.IsNullOrWhiteSpace(key) || key.Length < 32)
            throw new InvalidOperationException(
                "JwtSettings:Key is missing or shorter than 32 characters. Set it via User Secrets or the JwtSettings__Key environment variable.");
    }
}
