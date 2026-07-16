using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MohsinPortfolio.Infrastructure.Data;

namespace MohsinPortfolio.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EducationController : ControllerBase
{
    private readonly PortfolioDbContext _context;


    public EducationController(
        PortfolioDbContext context)
    {
        _context = context;
    }


    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var education =
            await _context.Educations
            .OrderByDescending(x => x.EndDate)
            .ToListAsync();


        return Ok(education);
    }
}