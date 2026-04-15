using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ContactManagement.API.Data;
using ContactManagement.API.Models;

namespace ContactManagement.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmailTemplatesController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public EmailTemplatesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/emailtemplates
        [HttpGet]
        public async Task<ActionResult<IEnumerable<EmailTemplate>>> GetEmailTemplates(
            [FromQuery] string? industry = null,
            [FromQuery] string? region = null,
            [FromQuery] string? sequence = null,
            [FromQuery] string? search = null)
        {
            var query = _context.EmailTemplates.AsQueryable();

            if (!string.IsNullOrEmpty(industry))
            {
                query = query.Where(t => t.Industries.Contains(industry));
            }

            if (!string.IsNullOrEmpty(region))
            {
                query = query.Where(t => t.Regions.Contains(region));
            }

            if (!string.IsNullOrEmpty(sequence))
            {
                query = query.Where(t => t.SequencePosition == sequence);
            }

            if (!string.IsNullOrEmpty(search))
            {
                search = search.ToLower();
                query = query.Where(t =>
                    t.Name.ToLower().Contains(search) ||
                    t.SubjectLine.ToLower().Contains(search));
            }

            return await query.OrderByDescending(t => t.CreatedAt).ToListAsync();
        }

        // GET: api/emailtemplates/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<EmailTemplate>> GetEmailTemplate(Guid id)
        {
            var template = await _context.EmailTemplates.FindAsync(id);
            if (template == null) return NotFound();
            return template;
        }

        // POST: api/emailtemplates
        [HttpPost]
        public async Task<ActionResult<EmailTemplate>> CreateEmailTemplate(EmailTemplate template)
        {
            template.Id = Guid.NewGuid();
            template.CreatedAt = DateTime.UtcNow;
            template.UpdatedAt = DateTime.UtcNow;

            _context.EmailTemplates.Add(template);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetEmailTemplate), new { id = template.Id }, template);
        }

        // PUT: api/emailtemplates/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateEmailTemplate(Guid id, EmailTemplate template)
        {
            if (id != template.Id) return BadRequest();

            var existingTemplate = await _context.EmailTemplates.FindAsync(id);
            if (existingTemplate == null) return NotFound();

            existingTemplate.Name = template.Name;
            existingTemplate.SubjectLine = template.SubjectLine;
            existingTemplate.PreviewText = template.PreviewText;
            existingTemplate.Body = template.Body;
            existingTemplate.SequencePosition = template.SequencePosition;
            existingTemplate.Industries = template.Industries;
            existingTemplate.Regions = template.Regions;
            existingTemplate.Status = template.Status;
            existingTemplate.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        // DELETE: api/emailtemplates/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEmailTemplate(Guid id)
        {
            var template = await _context.EmailTemplates.FindAsync(id);
            if (template == null) return NotFound();

            _context.EmailTemplates.Remove(template);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        // POST: api/emailtemplates/{id}/clone
        [HttpPost("{id}/clone")]
        public async Task<ActionResult<EmailTemplate>> CloneEmailTemplate(Guid id)
        {
            var template = await _context.EmailTemplates.FindAsync(id);
            if (template == null) return NotFound();

            var clonedTemplate = new EmailTemplate
            {
                Id = Guid.NewGuid(),
                Name = "Copy of " + template.Name,
                SubjectLine = template.SubjectLine,
                PreviewText = template.PreviewText,
                Body = template.Body,
                SequencePosition = template.SequencePosition,
                Industries = template.Industries,
                Regions = template.Regions,
                Status = "draft",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _context.EmailTemplates.Add(clonedTemplate);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetEmailTemplate), new { id = clonedTemplate.Id }, clonedTemplate);
        }
    }
}
