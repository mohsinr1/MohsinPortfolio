using Microsoft.AspNetCore.Identity;

namespace MohsinPortfolio.Infrastructure.Data;

public static class IdentitySeeder
{
    public static async Task SeedAdminAsync(
        UserManager<ApplicationUser> userManager)
    {
        var adminEmail = "admin@portfolio.local";

        var adminPassword = "Admin123!";

        var existingUser =
            await userManager.FindByEmailAsync(adminEmail);


        if (existingUser == null)
        {
            var adminUser = new ApplicationUser
            {
                UserName = adminEmail,

                Email = adminEmail,

                EmailConfirmed = true
            };

            var result =
                await userManager.CreateAsync(
                    adminUser,
                    adminPassword);

            if (!result.Succeeded)
            {
                var errors = string.Join(
                    ", ",
                    result.Errors.Select(x =>
                        x.Description));

                throw new Exception(
                    $"Admin user creation failed: {errors}");
            }

            Console.WriteLine(
                "Admin user created successfully.");
        }
        else
        {
            var token =
                await userManager.GeneratePasswordResetTokenAsync(
                    existingUser);

            var result =
                await userManager.ResetPasswordAsync(
                    existingUser,
                    token,
                    adminPassword);

            if (!result.Succeeded)
            {
                var errors = string.Join(
                    ", ",
                    result.Errors.Select(x =>
                        x.Description));

                throw new Exception(
                    $"Password reset failed: {errors}");
            }

            Console.WriteLine(
                "Existing admin password reset successfully.");
        }
    }
}