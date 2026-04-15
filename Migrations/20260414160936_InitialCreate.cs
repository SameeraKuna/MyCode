using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ContactManagement.API.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Contacts",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CompanyName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Website = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    City = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Country = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    EmployeeCount = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Industry = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    FirstName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    LastName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    JobTitle = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Phone = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    LeadSource = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    UnsubscribedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Contacts", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "EmailTemplates",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    SubjectLine = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    PreviewText = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Body = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SequencePosition = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Industries = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Regions = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmailTemplates", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Contacts",
                columns: new[] { "Id", "City", "CompanyName", "Country", "CreatedAt", "Email", "EmployeeCount", "FirstName", "Industry", "JobTitle", "LastName", "LeadSource", "Notes", "Phone", "Status", "UnsubscribedAt", "Website" },
                values: new object[,]
                {
                    { new Guid("11111111-1111-1111-1111-111111111111"), "New York", "Acme Corp", "United States", new DateTime(2026, 4, 14, 16, 9, 35, 724, DateTimeKind.Utc).AddTicks(3753), "john.doe@acme.com", "51-100", "John", "SaaS", "CTO", "Doe", "Inbound form", null, null, "New", null, "https://acme.com" },
                    { new Guid("22222222-2222-2222-2222-222222222222"), "London", "TechStart Inc", "United Kingdom", new DateTime(2026, 4, 14, 16, 9, 35, 724, DateTimeKind.Utc).AddTicks(3849), "jane.smith@techstart.io", "10-50", "Jane", "Fintech", "CEO", "Smith", "LinkedIn", null, null, "New", null, "https://techstart.io" }
                });

            migrationBuilder.InsertData(
                table: "EmailTemplates",
                columns: new[] { "Id", "Body", "CreatedAt", "Industries", "Name", "PreviewText", "Regions", "SequencePosition", "Status", "SubjectLine", "UpdatedAt" },
                values: new object[] { new Guid("33333333-3333-3333-3333-333333333333"), "Hi {{first_name}},\n\nI hope this email finds you well.\n\nI noticed {{company_name}} is doing great work in the SaaS space.\n\nWould you be open to a quick call?\n\nBest regards\n\n{{unsubscribe_link}}", new DateTime(2026, 4, 14, 16, 9, 35, 724, DateTimeKind.Utc).AddTicks(7822), "[\"SaaS\"]", "Initial Outreach - SaaS", "I noticed your company...", "[\"North America\", \"Europe\"]", "first", "published", "Quick question about {{company_name}}", new DateTime(2026, 4, 14, 16, 9, 35, 724, DateTimeKind.Utc).AddTicks(7904) });

            migrationBuilder.CreateIndex(
                name: "IX_Contacts_Email_CompanyName",
                table: "Contacts",
                columns: new[] { "Email", "CompanyName" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Contacts");

            migrationBuilder.DropTable(
                name: "EmailTemplates");
        }
    }
}
