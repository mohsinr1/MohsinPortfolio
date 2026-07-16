using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MohsinPortfolio.Domain.Entities;
using MohsinPortfolio.Infrastructure.Data;

namespace MohsinPortfolio.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProjectsController : ControllerBase
{
    private readonly PortfolioDbContext _context;

    public ProjectsController(
        PortfolioDbContext context)
    {
        _context = context;
    }


    // PUBLIC
    // Anyone can view projects

    [HttpGet]
    public async Task<IActionResult> GetProjects()
    {
        var projects =
            await _context.Projects
                .ToListAsync();

        return Ok(projects);
    }


    // ADMIN ONLY
    // Add project

    [Authorize]
    [HttpPost]
    public async Task<IActionResult> CreateProject(
        Project project)
    {
        _context.Projects.Add(project);

        await _context.SaveChangesAsync();

        return CreatedAtAction(
            nameof(GetProjects),
            new { id = project.Id },
            project);
    }


    // ADMIN ONLY
    // Update project

    [Authorize]
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateProject(
        int id,
        Project project)
    {
        if (id != project.Id)
        {
            return BadRequest();
        }

        var existingProject =
            await _context.Projects
                .FindAsync(id);

        if (existingProject == null)
        {
            return NotFound();
        }

        existingProject.Title =
            project.Title;

        existingProject.Description =
            project.Description;

        existingProject.Technologies =
            project.Technologies;

        existingProject.GithubUrl =
            project.GithubUrl;

        existingProject.LiveUrl =
            project.LiveUrl;

        await _context.SaveChangesAsync();

        return Ok(existingProject);
    }


    // ADMIN ONLY
    // Delete project

    [Authorize]
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteProject(
        int id)
    {
        var project =
            await _context.Projects
                .FindAsync(id);

        if (project == null)
        {
            return NotFound();
        }

        _context.Projects.Remove(project);

        await _context.SaveChangesAsync();

        return NoContent();
    }
}