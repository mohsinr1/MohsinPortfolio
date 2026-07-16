using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MohsinPortfolio.Infrastructure.Data;

namespace MohsinPortfolio.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ExperienceController : ControllerBase
{
    private readonly PortfolioDbContext _context;

    public ExperienceController(PortfolioDbContext context)
    {
        _context = context;
    }


    [HttpGet]
    public async Task<IActionResult> GetExperience()
    {
        var experience = await _context.Experiences
            .OrderByDescending(x => x.StartDate)
            .ToListAsync();

        return Ok(experience);
    }
}