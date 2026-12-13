using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MohsinPortfolio.Infrastructure.Data;
using MohsinPortfolio.Domain.Entities;
using Microsoft.AspNetCore.Authorization;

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

    [Authorize]
    [HttpPost]
    public async Task<IActionResult> Create(Education education)
    {
        _context.Educations.Add(education);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(Get), new { id = education.Id }, education);
    }

    [Authorize]
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, Education education)
    {
        if (id != education.Id) return BadRequest();

        var existing = await _context.Educations.FindAsync(id);
        if (existing == null) return NotFound();

        existing.Degree = education.Degree;
        existing.Institution = education.Institution;
        existing.FieldOfStudy = education.FieldOfStudy;
        existing.StartDate = education.StartDate;
        existing.EndDate = education.EndDate;
        existing.Description = education.Description;

        await _context.SaveChangesAsync();
        return Ok(existing);
    }

    [Authorize]
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var existing = await _context.Educations.FindAsync(id);
        if (existing == null) return NotFound();

        _context.Educations.Remove(existing);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}