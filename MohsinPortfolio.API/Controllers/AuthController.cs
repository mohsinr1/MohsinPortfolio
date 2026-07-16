using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MohsinPortfolio.API.Models;
using MohsinPortfolio.Infrastructure.Data;

namespace MohsinPortfolio.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly UserManager<ApplicationUser> _userManager;

    private readonly SignInManager<ApplicationUser> _signInManager;


    public AuthController(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager)
    {
        _userManager = userManager;

        _signInManager = signInManager;
    }


    [HttpPost("login")]
    public async Task<IActionResult> Login(
        LoginRequest request)
    {
        var user =
            await _userManager
                .FindByEmailAsync(request.Email);


        if (user == null)
        {
            return Unauthorized(
                "Invalid email or password.");
        }


        var result =
            await _signInManager
                .PasswordSignInAsync(
                    user.UserName!,
                    request.Password,
                    isPersistent: true,
                    lockoutOnFailure: true);


        if (!result.Succeeded)
        {
            return Unauthorized(
                "Invalid email or password.");
        }


        return Ok(new
        {
            message = "Login successful"
        });
    }


    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        await _signInManager.SignOutAsync();

        return Ok(new
        {
            message = "Logout successful"
        });
    }
}