using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ContactManagement.API.Data;
using ContactManagement.API.Models;

namespace ContactManagement.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ContactsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public ContactsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/contacts
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Contact>>> GetContacts(
            [FromQuery] string? industry = null,
            [FromQuery] string? status = null,
            [FromQuery] string? search = null)
        {
            var query = _context.Contacts.AsQueryable();

            if (!string.IsNullOrEmpty(industry))
            {
                query = query.Where(c => c.Industry == industry);
            }

            if (!string.IsNullOrEmpty(status))
            {
                query = query.Where(c => c.Status == status);
            }

            if (!string.IsNullOrEmpty(search))
            {
                search = search.ToLower();
                query = query.Where(c =>
                    c.CompanyName.ToLower().Contains(search) ||
                    (c.FirstName != null && c.FirstName.ToLower().Contains(search)) ||
                    (c.LastName != null && c.LastName.ToLower().Contains(search)) ||
                    c.Email.ToLower().Contains(search));
            }

            return await query.OrderByDescending(c => c.CreatedAt).ToListAsync();
        }

        // GET: api/contacts/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<Contact>> GetContact(Guid id)
        {
            var contact = await _context.Contacts.FindAsync(id);
            if (contact == null) return NotFound();
            return contact;
        }

        // POST: api/contacts
        [HttpPost]
        public async Task<ActionResult<Contact>> CreateContact(Contact contact)
        {
            var existingContact = await _context.Contacts
                .FirstOrDefaultAsync(c => c.Email == contact.Email && c.CompanyName == contact.CompanyName);

            if (existingContact != null)
            {
                return Conflict(new { message = "A contact with this email already exists for this company." });
            }

            contact.Id = Guid.NewGuid();
            contact.CreatedAt = DateTime.UtcNow;
            contact.Status = "New";

            _context.Contacts.Add(contact);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetContact), new { id = contact.Id }, contact);
        }

        // PUT: api/contacts/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateContact(Guid id, Contact contact)
        {
            if (id != contact.Id) return BadRequest();

            var existingContact = await _context.Contacts.FindAsync(id);
            if (existingContact == null) return NotFound();

            existingContact.CompanyName = contact.CompanyName;
            existingContact.Website = contact.Website;
            existingContact.City = contact.City;
            existingContact.Country = contact.Country;
            existingContact.EmployeeCount = contact.EmployeeCount;
            existingContact.Industry = contact.Industry;
            existingContact.FirstName = contact.FirstName;
            existingContact.LastName = contact.LastName;
            existingContact.Email = contact.Email;
            existingContact.JobTitle = contact.JobTitle;
            existingContact.Phone = contact.Phone;
            existingContact.LeadSource = contact.LeadSource;
            existingContact.Notes = contact.Notes;
            existingContact.Status = contact.Status;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        // DELETE: api/contacts/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteContact(Guid id)
        {
            var contact = await _context.Contacts.FindAsync(id);
            if (contact == null) return NotFound();

            _context.Contacts.Remove(contact);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
