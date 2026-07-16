using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using MohsinPortfolio.Domain.Entities;

namespace MohsinPortfolio.Infrastructure.Data;

public class PortfolioDbContext
    : IdentityDbContext<ApplicationUser>
{
    public PortfolioDbContext(
        DbContextOptions<PortfolioDbContext> options)
        : base(options)
    {
    }

    public DbSet<Project> Projects { get; set; }

    public DbSet<Experience> Experiences { get; set; }

    public DbSet<Certification> Certifications { get; set; }

    public DbSet<Education> Educations { get; set; }
}