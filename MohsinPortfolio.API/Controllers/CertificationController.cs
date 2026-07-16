using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MohsinPortfolio.Infrastructure.Data;

namespace MohsinPortfolio.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CertificationController : ControllerBase
{
    private readonly PortfolioDbContext _context;

    public CertificationController(
        PortfolioDbContext context)
    {
        _context = context;
    }


    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var certifications =
            await _context.Certifications
            .OrderByDescending(x => x.IssueDate)
            .ToListAsync();


        return Ok(certifications);
    }
}