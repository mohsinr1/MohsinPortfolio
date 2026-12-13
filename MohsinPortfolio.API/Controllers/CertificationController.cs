using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MohsinPortfolio.Infrastructure.Data;
using MohsinPortfolio.Domain.Entities;
using Microsoft.AspNetCore.Authorization;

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

    [Authorize]
    [HttpPost]
    public async Task<IActionResult> Create(Certification certification)
    {
        _context.Certifications.Add(certification);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(Get), new { id = certification.Id }, certification);
    }

    [Authorize]
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, Certification certification)
    {
        if (id != certification.Id) return BadRequest();

        var existing = await _context.Certifications.FindAsync(id);
        if (existing == null) return NotFound();

        existing.Name = certification.Name;
        existing.Issuer = certification.Issuer;
        existing.IssueDate = certification.IssueDate;
        existing.ExpiryDate = certification.ExpiryDate;
        existing.RelatedSkills = certification.RelatedSkills;
        existing.CredentialUrl = certification.CredentialUrl;

        await _context.SaveChangesAsync();
        return Ok(existing);
    }

    [Authorize]
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var existing = await _context.Certifications.FindAsync(id);
        if (existing == null) return NotFound();

        _context.Certifications.Remove(existing);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}