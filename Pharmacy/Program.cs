
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Pharmacy.BLL.Entities;
using Pharmacy.DAL.Context;
using Pharmacy.BLL.Interfaces;
using Pharmacy.BLL.Services;
using Pharmacy.DAL.Repositories;

namespace Pharmacy
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddDbContext<PharmacyDbContext>(options =>
                options.UseSqlServer(
                    builder.Configuration.GetConnectionString("DefaultConnection")
                )
            );

            builder.Services
                .AddIdentity<ApplicationUser, IdentityRole>()
                .AddEntityFrameworkStores<PharmacyDbContext>()
                .AddDefaultTokenProviders();

            builder.Services.ConfigureApplicationCookie(options =>
            {
                options.LoginPath = "/Account/Login";
                options.AccessDeniedPath = "/Account/AccessDenied";
            });

            builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
            builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
            builder.Services.AddScoped<ICategoryService, CategoryService>();

            builder.Services.AddScoped<IMedicineRepository, MedicineRepository>();
            builder.Services.AddScoped<IMedicineService, MedicineService>();

            builder.Services.AddScoped<IBranchRepository, BranchRepository>();
            builder.Services.AddScoped<IBranchService, BranchService>();

            builder.Services.AddScoped<IBranchInventoryRepository, BranchInventoryRepository>();
            builder.Services.AddScoped<IBranchInventoryService, BranchInventoryService>();

            builder.Services.AddScoped<IMedicineBatchRepository, MedicineBatchRepository>();
            builder.Services.AddScoped<IMedicineBatchService, MedicineBatchService>();

            builder.Services.AddScoped<IOrderRepository, OrderRepository>();
            builder.Services.AddScoped<IOrderService, OrderService>();

            builder.Services.AddScoped<ICartRepository, CartRepository>();
            builder.Services.AddScoped<ICartService, CartService>();

            builder.Services.AddControllersWithViews();

            var app = builder.Build();

            await SeedRolesAndAdminAsync(app.Services, app.Configuration);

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

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            await app.RunAsync();
        }

        private static async Task SeedRolesAndAdminAsync(
            IServiceProvider services,
            IConfiguration configuration)
        {
            using var scope = services.CreateScope();

            var serviceProvider = scope.ServiceProvider;

            var roleManager =
                serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();

            var userManager =
                serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();

            var logger =
                serviceProvider.GetRequiredService<ILogger<Program>>();

            string[] roles = { "Admin", "Customer" };

            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    var roleResult = await roleManager.CreateAsync(
                        new IdentityRole(role));

                    if (!roleResult.Succeeded)
                    {
                        throw new InvalidOperationException(
                            $"Could not create role {role}: " +
                            string.Join(", ", roleResult.Errors.Select(e => e.Description))
                        );
                    }
                }
            }

            var adminEmail = configuration["AdminSeed:Email"];
            var adminPassword = configuration["AdminSeed:Password"];

            if (string.IsNullOrWhiteSpace(adminEmail) ||
                string.IsNullOrWhiteSpace(adminPassword))
            {
                logger.LogWarning(
                    "Admin account was not created. Configure AdminSeed:Email and AdminSeed:Password."
                );

                return;
            }

            var admin = await userManager.FindByEmailAsync(adminEmail);

            if (admin != null)
            {
                if (!await userManager.IsInRoleAsync(admin, "Admin"))
                {
                    logger.LogWarning(
                        "The configured admin email already belongs to a non-admin account. No role was changed."
                    );
                }

                return;
            }

            admin = new ApplicationUser
            {
                FullName = "System Administrator",
                UserName = adminEmail,
                Email = adminEmail,
                EmailConfirmed = true
            };

            var createResult = await userManager.CreateAsync(
                admin,
                adminPassword
            );

            if (!createResult.Succeeded)
            {
                throw new InvalidOperationException(
                    "Could not create admin account: " +
                    string.Join(", ", createResult.Errors.Select(e => e.Description))
                );
            }

            var addRoleResult = await userManager.AddToRoleAsync(
                admin,
                "Admin"
            );

            if (!addRoleResult.Succeeded)
            {
                await userManager.DeleteAsync(admin);

                throw new InvalidOperationException(
                    "Could not assign Admin role: " +
                    string.Join(", ", addRoleResult.Errors.Select(e => e.Description))
                );
            }

            logger.LogInformation("Admin account created successfully.");
        }
    }
}
