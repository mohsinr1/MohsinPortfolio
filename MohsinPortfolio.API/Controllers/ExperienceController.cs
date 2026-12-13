using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MohsinPortfolio.Infrastructure.Data;
using MohsinPortfolio.Domain.Entities;
using Microsoft.AspNetCore.Authorization;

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

    [Authorize]
    [HttpPost]
    public async Task<IActionResult> CreateExperience(Experience experience)
    {
        _context.Experiences.Add(experience);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetExperience), new { id = experience.Id }, experience);
    }

    [Authorize]
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateExperience(int id, Experience experience)
    {
        if (id != experience.Id) return BadRequest();

        var existing = await _context.Experiences.FindAsync(id);
        if (existing == null) return NotFound();

        existing.CompanyName = experience.CompanyName;
        existing.Role = experience.Role;
        existing.StartDate = experience.StartDate;
        existing.EndDate = experience.EndDate;
        existing.Description = experience.Description;

        await _context.SaveChangesAsync();
        return Ok(existing);
    }

    [Authorize]
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteExperience(int id)
    {
        var existing = await _context.Experiences.FindAsync(id);
        if (existing == null) return NotFound();

        _context.Experiences.Remove(existing);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}