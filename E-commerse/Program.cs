using Infrastructur;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace E_commerse;

public class Program
{
    public static async Task Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Add MVC + API controllers
        builder.Services.AddControllersWithViews();
        builder.Services.AddControllers();

        // Register Infrastructure (DbContext + Identity + JWT)
        builder.Services.AddInfrastructure(builder.Configuration);

        // Register MediatR — scans Application assembly for all Handlers
        builder.Services.AddMediatR(cfg =>
            cfg.RegisterServicesFromAssembly(typeof(Application.Commands.Products.AddProductCommand).Assembly));

        var app = builder.Build();

        // ─── Auto-migrate & Seed Roles ────────────────────────────────────────
        using (var scope = app.Services.CreateScope())
        {
            var services = scope.ServiceProvider;
            try
            {
                // 1. Apply pending migrations (creates DB if it doesn't exist)
                var context = services.GetRequiredService<Infrastructur.Date.ApplicationContext>();
                await context.Database.MigrateAsync();

                // 2. Seed roles
                var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
                foreach (var role in new[] { "Customer", "Vendor", "Admin" })
                {
                    if (!await roleManager.RoleExistsAsync(role))
                        await roleManager.CreateAsync(new IdentityRole(role));
                }
            }
            catch (Exception ex)
            {
                var logger = services.GetRequiredService<ILogger<Program>>();
                logger.LogError(ex, "An error occurred during migration or role seeding.");
            }
        }

        if (!app.Environment.IsDevelopment())
        {
            app.UseExceptionHandler("/Home/Error");
            app.UseHsts();
        }

        app.UseHttpsRedirection();
        app.UseRouting();

        app.UseAuthentication();
        app.UseAuthorization();

        app.MapStaticAssets();
        app.MapControllers();
        app.MapControllerRoute(
            name: "default",
            pattern: "{controller=Home}/{action=Index}/{id?}")
            .WithStaticAssets();

        await app.RunAsync();
    }
}
