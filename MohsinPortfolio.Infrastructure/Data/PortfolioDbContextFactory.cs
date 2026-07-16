using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace MohsinPortfolio.Infrastructure.Data;

public class PortfolioDbContextFactory
    : IDesignTimeDbContextFactory<PortfolioDbContext>
{
    public PortfolioDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<PortfolioDbContext>();

        optionsBuilder.UseSqlServer(
            "Server=(localdb)\\MSSQLLocalDB;Database=MohsinPortfolioDB;Trusted_Connection=True;MultipleActiveResultSets=true");

        return new PortfolioDbContext(optionsBuilder.Options);
    }
}