using Microsoft.AspNetCore.Identity;

namespace TKDK.Helpers
{
    public static class PersonelSeed
    {
        public static async Task CreateUserAsync(
            UserManager<IdentityUser> userManager,
            string username,
            string email,
            string role,
            string? password)
        {
            if (string.IsNullOrWhiteSpace(password))
            {
                throw new Exception(
                    $"{role} şifresi yapılandırılmamış.");
            }

            var user = await userManager.FindByNameAsync(username);

            if (user == null)
            {
                user = new IdentityUser
                {
                    UserName = username,
                    Email = email,
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(
                    user, password);

                if (!result.Succeeded)
                {
                    throw new Exception(
                        string.Join(", ",
                            result.Errors.Select(x => x.Description)));
                }
            }

            if (!await userManager.IsInRoleAsync(user, role))
            {
                var roleResult = await userManager.AddToRoleAsync(
                    user, role);

                if (!roleResult.Succeeded)
                {
                    throw new Exception(
                        string.Join(", ",
                            roleResult.Errors.Select(x => x.Description)));
                }
            }
        }
    }
}





