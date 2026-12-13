using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using MohsinPortfolio.Infrastructure.Data;

#nullable disable

namespace MohsinPortfolio.Infrastructure.Migrations;

[DbContext(typeof(PortfolioDbContext))]
[Migration("20261213040000_AddCertificationDetailsAndProfileContent")]
public partial class AddCertificationDetailsAndProfileContent : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<DateTime>(
            name: "ExpiryDate",
            table: "Certifications",
            type: "datetime2",
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "RelatedSkills",
            table: "Certifications",
            type: "nvarchar(max)",
            nullable: true);

        migrationBuilder.Sql(
"""
            IF EXISTS (
                SELECT 1 FROM [Certifications]
                WHERE [Name] = N'ISC2 Certified in CyberSecurity' AND [Issuer] = N'ISC2'
            )
            BEGIN
                UPDATE [Certifications]
                SET [Name] = N'Certified in Cybersecurity (CC)',
                    [IssueDate] = '2026-02-01',
                    [ExpiryDate] = '2029-02-01'
                WHERE [Name] = N'ISC2 Certified in CyberSecurity' AND [Issuer] = N'ISC2';
            END

            IF NOT EXISTS (SELECT 1 FROM [Certifications] WHERE [Name] = N'Certified in Cybersecurity (CC)' AND [Issuer] = N'ISC2')
                INSERT INTO [Certifications] ([Name], [Issuer], [IssueDate], [ExpiryDate], [RelatedSkills], [CredentialUrl])
                VALUES (N'Certified in Cybersecurity (CC)', N'ISC2', '2026-02-01', '2029-02-01', NULL, NULL);

            IF NOT EXISTS (SELECT 1 FROM [Certifications] WHERE [Name] = N'SOC Member' AND [Issuer] = N'LetsDefend')
                INSERT INTO [Certifications] ([Name], [Issuer], [IssueDate], [ExpiryDate], [RelatedSkills], [CredentialUrl])
                VALUES (N'SOC Member', N'LetsDefend', '2025-11-01', NULL, NULL, NULL);

            IF NOT EXISTS (SELECT 1 FROM [Certifications] WHERE [Name] = N'Fortinet Certified Fundamentals Cybersecurity' AND [Issuer] = N'Fortinet')
                INSERT INTO [Certifications] ([Name], [Issuer], [IssueDate], [ExpiryDate], [RelatedSkills], [CredentialUrl])
                VALUES (N'Fortinet Certified Fundamentals Cybersecurity', N'Fortinet', '2025-01-01', '2027-01-01', N'Network Security', NULL);

            IF NOT EXISTS (SELECT 1 FROM [Certifications] WHERE [Name] = N'iPECS Cloud Specialist' AND [Issuer] = N'PRAGMA')
                INSERT INTO [Certifications] ([Name], [Issuer], [IssueDate], [ExpiryDate], [RelatedSkills], [CredentialUrl])
                VALUES (N'iPECS Cloud Specialist', N'PRAGMA', '2024-05-01', '2027-05-01', NULL, NULL);

            IF NOT EXISTS (SELECT 1 FROM [Certifications] WHERE [Name] = N'Building Your Technology Skills' AND [Issuer] = N'LinkedIn')
                INSERT INTO [Certifications] ([Name], [Issuer], [IssueDate], [ExpiryDate], [RelatedSkills], [CredentialUrl])
                VALUES (N'Building Your Technology Skills', N'LinkedIn', '2022-04-01', NULL, N'Problem Solving', NULL);

            IF NOT EXISTS (SELECT 1 FROM [Certifications] WHERE [Name] = N'The 5-Day Excel Challenge' AND [Issuer] = N'LinkedIn')
                INSERT INTO [Certifications] ([Name], [Issuer], [IssueDate], [ExpiryDate], [RelatedSkills], [CredentialUrl])
                VALUES (N'The 5-Day Excel Challenge', N'LinkedIn', '2021-09-01', NULL, NULL, NULL);

            IF NOT EXISTS (SELECT 1 FROM [Certifications] WHERE [Name] = N'CompTIA PenTest+ (PT0-001): 1 Planning and Scoping' AND [Issuer] = N'LinkedIn')
                INSERT INTO [Certifications] ([Name], [Issuer], [IssueDate], [ExpiryDate], [RelatedSkills], [CredentialUrl])
                VALUES (N'CompTIA PenTest+ (PT0-001): 1 Planning and Scoping', N'LinkedIn', '2020-07-01', NULL, NULL, NULL);

            IF NOT EXISTS (SELECT 1 FROM [Certifications] WHERE [Name] = N'CompTIA PenTest+ (PT0-001): 2 Survey the Target' AND [Issuer] = N'LinkedIn')
                INSERT INTO [Certifications] ([Name], [Issuer], [IssueDate], [ExpiryDate], [RelatedSkills], [CredentialUrl])
                VALUES (N'CompTIA PenTest+ (PT0-001): 2 Survey the Target', N'LinkedIn', '2020-10-01', NULL, NULL, NULL);

            IF NOT EXISTS (SELECT 1 FROM [Certifications] WHERE [Name] = N'CompTIA IT Fundamentals (FC0-U61) Cert Prep 2: Files and Applications, Networking, and Security' AND [Issuer] = N'LinkedIn')
                INSERT INTO [Certifications] ([Name], [Issuer], [IssueDate], [ExpiryDate], [RelatedSkills], [CredentialUrl])
                VALUES (N'CompTIA IT Fundamentals (FC0-U61) Cert Prep 2: Files and Applications, Networking, and Security', N'LinkedIn', '2021-08-01', NULL, NULL, NULL);

            IF NOT EXISTS (SELECT 1 FROM [Certifications] WHERE [Name] = N'Learning Django' AND [Issuer] = N'LinkedIn')
                INSERT INTO [Certifications] ([Name], [Issuer], [IssueDate], [ExpiryDate], [RelatedSkills], [CredentialUrl])
                VALUES (N'Learning Django', N'LinkedIn', '2021-08-01', NULL, NULL, NULL);

            IF EXISTS (
                SELECT 1 FROM [Experiences]
                WHERE [CompanyName] = N'Fidelity Group Limited'
                  AND [Role] = N'Technical Services Engineer'
                  AND [StartDate] = '2022-10-30'
            )
            BEGIN
                UPDATE [Experiences]
                SET [CompanyName] = N'Fidelity Group | Empowering Everything as a Service · Henley-on-Thames, England, United Kingdom',
                    [Role] = N'Technical Services Engineer',
                    [StartDate] = '2022-11-01',
                    [EndDate] = '2025-08-01',
                    [Description] = N'Managed customer network installations, including broadband setup, internal and external Cat6 cabling, and new site deployments.
Installed and configured hosted telephony systems (Yealink, Gamma Telecom, 3CX, LG IPECS) and on-premises telephone systems (Unify, Mitel, LG).
Installed and tested fiber cables and networks, commissioned FTTP and leased lines, and performed structured cabling works.
Configured and maintained VPNs and VLANs to ensure secure and segregated networks.
Conducted site surveys for hosted telephony, Wi-Fi, and Starlink installations; carried out end-to-end deployment and testing.
Installed and supported Ubiquiti UniFi and Starlink Wi-Fi networks, focusing on reliability and coverage.
Managed stock, procurement, and equipment logistics; tracked customer requests through the ticketing system.
Certifications: Excel Certified Installer; UniFi Wireless Admin (UWA).'
                WHERE [CompanyName] = N'Fidelity Group Limited'
                  AND [Role] = N'Technical Services Engineer'
                  AND [StartDate] = '2022-10-30';
            END

            IF NOT EXISTS (SELECT 1 FROM [Experiences] WHERE [Role] = N'Technical Services Engineer' AND [StartDate] = '2022-11-01')
                INSERT INTO [Experiences] ([CompanyName], [Role], [StartDate], [EndDate], [Description])
                VALUES (
                    N'Fidelity Group | Empowering Everything as a Service · Henley-on-Thames, England, United Kingdom',
                    N'Technical Services Engineer',
                    '2022-11-01',
                    '2025-08-01',
                    N'Managed customer network installations, including broadband setup, internal and external Cat6 cabling, and new site deployments.
Installed and configured hosted telephony systems (Yealink, Gamma Telecom, 3CX, LG IPECS) and on-premises telephone systems (Unify, Mitel, LG).
Installed and tested fiber cables and networks, commissioned FTTP and leased lines, and performed structured cabling works.
Configured and maintained VPNs and VLANs to ensure secure and segregated networks.
Conducted site surveys for hosted telephony, Wi-Fi, and Starlink installations; carried out end-to-end deployment and testing.
Installed and supported Ubiquiti UniFi and Starlink Wi-Fi networks, focusing on reliability and coverage.
Managed stock, procurement, and equipment logistics; tracked customer requests through the ticketing system.
Certifications: Excel Certified Installer; UniFi Wireless Admin (UWA).'
                );

            IF NOT EXISTS (SELECT 1 FROM [Experiences] WHERE [Role] = N'Technical Service Engineer (Seconded to Development Team)' AND [StartDate] = '2025-05-01')
                INSERT INTO [Experiences] ([CompanyName], [Role], [StartDate], [EndDate], [Description])
                VALUES (
                    N'Fidelity Group | Empowering Everything as a Service · Henley-on-Thames, England, United Kingdom · Hybrid',
                    N'Technical Service Engineer (Seconded to Development Team)',
                    '2025-05-01',
                    NULL,
                    N'Officially seconded to the Development Team to support software development and modernization projects.
Contributing to the migration of enterprise systems from .NET Framework 4.7 to .NET 6 using Blazor Server.
Developing partner commission reporting, customer search and filtering, and Power BI embedding with JavaScript interop.
Enhancing integrations with Redis caching, Telerik UI components, and custom authentication flows.
Bridging Technical Services and Development by translating operational requirements into scalable development solutions.'
                );

            IF NOT EXISTS (SELECT 1 FROM [Experiences] WHERE [Role] = N'Information Technology Field Engineer' AND [CompanyName] = N'Barron McCann Limited' AND [StartDate] = '2022-06-01')
                INSERT INTO [Experiences] ([CompanyName], [Role], [StartDate], [EndDate], [Description])
                VALUES (N'Barron McCann Limited · Contract · Derby, England, United Kingdom', N'Information Technology Field Engineer', '2022-06-01', '2022-11-01', N'Hardware installation, field installation, and technical support.');

            IF NOT EXISTS (SELECT 1 FROM [Experiences] WHERE [Role] = N'Information Technology Intern' AND [CompanyName] = N'Fauji Fertilizer Bin Qaism Limited' AND [StartDate] = '2018-06-01')
                INSERT INTO [Experiences] ([CompanyName], [Role], [StartDate], [EndDate], [Description])
                VALUES (N'Fauji Fertilizer Bin Qaism Limited', N'Information Technology Intern', '2018-06-01', '2018-09-01', N'Information technology internship focused on practical support and problem solving.');
""");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(name: "ExpiryDate", table: "Certifications");
        migrationBuilder.DropColumn(name: "RelatedSkills", table: "Certifications");
    }
}
