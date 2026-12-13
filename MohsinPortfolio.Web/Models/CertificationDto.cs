namespace MohsinPortfolio.Web.Models;

public class CertificationDto
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Issuer { get; set; } = string.Empty;

    public DateTime IssueDate { get; set; }

    public DateTime? ExpiryDate { get; set; }

    public string? RelatedSkills { get; set; }

    public string? CredentialUrl { get; set; }
}