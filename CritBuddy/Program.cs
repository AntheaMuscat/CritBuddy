using CritBuddy.Data;                     
using Microsoft.AspNetCore.Identity;      
using Microsoft.EntityFrameworkCore;
using CritBuddy.Repositories;
using CritBuddy.Services;

namespace CritBuddy
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);


            // Add services to the container.
            builder.Services.AddControllersWithViews();

            builder.Services.AddDbContext<CritBuddyDbContext>(
                options => options.UseSqlServer(
                    builder.Configuration.GetConnectionString("CritBuddyDbConnectionString"))
                );

            builder.Services.AddIdentity<IdentityUser, IdentityRole>()
                .AddEntityFrameworkStores<CritBuddyDbContext>();

            // The API returns 401 instead of redirecting to the sign-in page
            builder.Services.ConfigureApplicationCookie(options =>
            {
                options.Events.OnRedirectToLogin = context =>
                {
                    if (context.Request.Path.StartsWithSegments("/api"))
                    {
                        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                        return context.Response.WriteAsJsonAsync(new { error = "Please sign in first." });
                    }

                    context.Response.Redirect(context.RedirectUri);
                    return Task.CompletedTask;
                };
            });

            builder.Services.AddScoped<IImageRepository, CloudinaryImageRepository>();

            builder.Services.AddScoped<IDesignCritic, CodexDesignCritic>();
            builder.Services.AddScoped<ICritiqueRepository, CritiqueRepository>();

            var app = builder.Build();

            using (var scope = app.Services.CreateScope())
            {
                await TestAccounts.CreateAsync(scope.ServiceProvider, app.Configuration);
            }

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthentication();      
            app.UseAuthorization();        

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            app.Run();
        }
    }
}