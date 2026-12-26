using Microsoft.AspNetCore.Identity;

namespace CritBuddy.Data
{
    public static class TestAccounts
    {
        public static async Task CreateAsync(IServiceProvider services, IConfiguration configuration)
        {
            var userManager = services.GetRequiredService<UserManager<IdentityUser>>();
            var password = configuration["TestAccounts:Password"]
                ?? throw new InvalidOperationException("Add TestAccounts:Password to user secrets.");

            foreach (var email in new[] { "alex@critbuddy.test", "sam@critbuddy.test" })
            {
                if (await userManager.FindByNameAsync(email) != null)
                    continue;

                var user = new IdentityUser { UserName = email, Email = email };
                var result = await userManager.CreateAsync(user, password);
                if (!result.Succeeded)
                    throw new InvalidOperationException(
                        string.Join(" ", result.Errors.Select(e => e.Description)));
            }
        }
    }
}