using Microsoft.AspNetCore.Identity;

namespace MohsinPortfolio.Infrastructure.Data;

public static class IdentitySeeder
{
    public static async Task SeedAdminAsync(
        UserManager<ApplicationUser> userManager,
        string adminEmail,
        string adminPassword)
    {
        var existingUser =
            await userManager.FindByEmailAsync(adminEmail);

        if (existingUser != null)
        {
            var token =
                await userManager.GeneratePasswordResetTokenAsync(existingUser);
            var resetResult =
                await userManager.ResetPasswordAsync(
                    existingUser,
                    token,
                    adminPassword);

            if (!resetResult.Succeeded)
            {
                var errors = string.Join(
                    ", ",
                    resetResult.Errors.Select(x => x.Description));

                throw new InvalidOperationException(
                    $"Configured admin password could not be applied: {errors}");
            }

            return;
        }

        var adminUser = new ApplicationUser
        {
            UserName = adminEmail,
            Email = adminEmail,
            EmailConfirmed = true
        };

        var result = await userManager.CreateAsync(adminUser, adminPassword);
        if (!result.Succeeded)
        {
            var errors = string.Join(
                ", ",
                result.Errors.Select(x => x.Description));

            throw new InvalidOperationException(
                $"Admin user creation failed: {errors}");
        }

        Console.WriteLine("Development admin user created.");
    }
}