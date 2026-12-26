using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace TKDK.Helpers
{
        public static class AdminSeed
        {
            public static async Task CreateAdminAsync(
                IServiceProvider serviceProvider,
                IConfiguration configuration)
            {
                var userManager = serviceProvider
                    .GetRequiredService<UserManager<IdentityUser>>();

                var roleManager = serviceProvider
                    .GetRequiredService<RoleManager<IdentityRole>>();

                string username = configuration["AdminSeed:Username"]
                    ?? throw new Exception("Admin kullanıcı adı tanımlanmamış.");

                string email = configuration["AdminSeed:Email"]
                    ?? throw new Exception("Admin e-posta adresi tanımlanmamış.");

                if (!await roleManager.RoleExistsAsync("Admin"))
                {
                    var roleResult = await roleManager.CreateAsync(
                        new IdentityRole("Admin"));

                    if (!roleResult.Succeeded)
                        throw new Exception("Admin rolü oluşturulamadı.");
                }

                var user = await userManager.FindByNameAsync(username);

                if (user == null)
                {
                    string password = configuration["AdminSeed:Password"]
                        ?? throw new Exception("Admin şifresi tanımlanmamış.");

                    user = new IdentityUser
                    {
                        UserName = username,
                        Email = email,
                        EmailConfirmed = true
                    };

                    var result = await userManager.CreateAsync(user, password);

                    if (!result.Succeeded)
                    {
                        throw new Exception(string.Join(", ",
                            result.Errors.Select(x => x.Description)));
                    }
                }

                if (!await userManager.IsInRoleAsync(user, "Admin"))
                {
                    var result = await userManager.AddToRoleAsync(user, "Admin");

                    if (!result.Succeeded)
                        throw new Exception("Admin rolü atanamadı.");
                }
            }

            public static async Task ResetAdminPasswordAsync(
                IServiceProvider serviceProvider,
                IConfiguration configuration)
            {
                var userManager = serviceProvider
                    .GetRequiredService<UserManager<IdentityUser>>();

                string username = configuration["AdminSeed:Username"]
                    ?? throw new Exception("Admin kullanıcı adı bulunamadı.");

                string password = configuration["AdminSeed:Password"]
                    ?? throw new Exception("Admin şifresi bulunamadı.");

                var user = await userManager.FindByNameAsync(username);

                if (user == null)
                    throw new Exception("Admin hesabı bulunamadı.");

                var token = await userManager.GeneratePasswordResetTokenAsync(user);

                var result = await userManager.ResetPasswordAsync(
                    user, token, password);

                if (!result.Succeeded)
                {
                    throw new Exception(string.Join(", ",
                        result.Errors.Select(x => x.Description)));
                }

                await userManager.ResetAccessFailedCountAsync(user);
                await userManager.SetLockoutEndDateAsync(user, null);
            }
        }
    }
