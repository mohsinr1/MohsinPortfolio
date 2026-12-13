using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using MohsinPortfolio.Infrastructure.Data;

#nullable disable

namespace MohsinPortfolio.Infrastructure.Migrations;

[DbContext(typeof(PortfolioDbContext))]
[Migration("20261213041000_CorrectSecondmentRoleTitle")]
public partial class CorrectSecondmentRoleTitle : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
            UPDATE [Experiences]
            SET [Role] = N'Technical Service Engineer (Seconded to Development Team)'
            WHERE [Role] = N'Technical Services Engineer (Seconded to Development Team)'
              AND [StartDate] = '2025-05-01';
            """);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
            UPDATE [Experiences]
            SET [Role] = N'Technical Services Engineer (Seconded to Development Team)'
            WHERE [Role] = N'Technical Service Engineer (Seconded to Development Team)'
              AND [StartDate] = '2025-05-01';
            """);
    }
}
