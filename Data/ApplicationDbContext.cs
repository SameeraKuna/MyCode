using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using ContactManagement.API.Models;

namespace ContactManagement.API.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Contact> Contacts { get; set; }
        public DbSet<EmailTemplate> EmailTemplates { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
            
            // Suppress the warning for dynamic seed data
            optionsBuilder.ConfigureWarnings(warnings =>
                warnings.Ignore(RelationalEventId.PendingModelChangesWarning));
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure Contact entity
            modelBuilder.Entity<Contact>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => new { e.Email, e.CompanyName }).IsUnique();
            });

            // Configure EmailTemplate entity
            modelBuilder.Entity<EmailTemplate>(entity =>
            {
                entity.HasKey(e => e.Id);
            });

            // Seed initial data
            SeedData(modelBuilder);
        }

        private void SeedData(ModelBuilder modelBuilder)
        {
            // Seed sample contacts
            modelBuilder.Entity<Contact>().HasData(
                new Contact
                {
                    Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
                    CompanyName = "Acme Corp",
                    Website = "https://acme.com",
                    City = "New York",
                    Country = "United States",
                    EmployeeCount = "51-100",
                    Industry = "SaaS",
                    FirstName = "John",
                    LastName = "Doe",
                    Email = "john.doe@acme.com",
                    JobTitle = "CTO",
                    LeadSource = "Inbound form",
                    Status = "New",
                    CreatedAt = DateTime.UtcNow
                },
                new Contact
                {
                    Id = Guid.Parse("22222222-2222-2222-2222-222222222222"),
                    CompanyName = "TechStart Inc",
                    Website = "https://techstart.io",
                    City = "London",
                    Country = "United Kingdom",
                    EmployeeCount = "10-50",
                    Industry = "Fintech",
                    FirstName = "Jane",
                    LastName = "Smith",
                    Email = "jane.smith@techstart.io",
                    JobTitle = "CEO",
                    LeadSource = "LinkedIn",
                    Status = "New",
                    CreatedAt = DateTime.UtcNow
                }
            );

            // Seed sample email templates
            modelBuilder.Entity<EmailTemplate>().HasData(
                new EmailTemplate
                {
                    Id = Guid.Parse("33333333-3333-3333-3333-333333333333"),
                    Name = "Initial Outreach - SaaS",
                    SubjectLine = "Quick question about {{company_name}}",
                    PreviewText = "I noticed your company...",
                    Body = "Hi {{first_name}},\n\nI hope this email finds you well.\n\nI noticed {{company_name}} is doing great work in the SaaS space.\n\nWould you be open to a quick call?\n\nBest regards\n\n{{unsubscribe_link}}",
                    SequencePosition = "first",
                    Industries = "[\"SaaS\"]",
                    Regions = "[\"North America\", \"Europe\"]",
                    Status = "published",
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                }
            );
        }
    }
}
