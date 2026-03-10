using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MovieTrackerAPI.Data;
using MovieTrackerAPI.Models;
using System.Net;
using System.Net.Mail;

namespace MovieTrackerAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MoviesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public MoviesController(AppDbContext context) => _context = context;

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Movie>>> GetMovies()
            => await _context.Movies.ToListAsync();

        [HttpGet("{id}")]
        public async Task<ActionResult<Movie>> GetMovie(int id)
        {
            var movie = await _context.Movies.FindAsync(id);
            return movie == null ? NotFound() : movie;
        }

        [HttpPost]
        public async Task<ActionResult<Movie>> PostMovie(Movie movie)
        {
            movie.CreatedDate = DateTime.Now;
            _context.Movies.Add(movie);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetMovie), new { id = movie.Id }, movie);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutMovie(int id, Movie movie)
        {
            if (id != movie.Id) return BadRequest();

            _context.Entry(movie).State = EntityState.Modified;

            try { await _context.SaveChangesAsync(); }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Movies.Any(e => e.Id == id)) return NotFound();
                throw;
            }
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteMovie(int id)
        {
            var movie = await _context.Movies.FindAsync(id);
            if (movie == null) return NotFound();

            _context.Movies.Remove(movie);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpPost("contact")]
        public IActionResult PostContact([FromBody] ContactMessage msg)
        {
            try
            {
                var myEmail = "tamerlansuleiman60@gmail.com";
                var appPassword = "i f j a l m j q g q w g p a p e";

                using var client = new SmtpClient("smtp.gmail.com", 587)
                {
                    Credentials = new NetworkCredential(myEmail, appPassword),
                    EnableSsl = true
                };

                var adminMail = new MailMessage(myEmail, myEmail)
                {
                    Subject = $"New Message: {msg.Subject}",
                    Body = $"Sender: {msg.Name}\n\nEmail: {msg.Email}\n\nMessage:\n{msg.Message}"
                };
                client.Send(adminMail);

                var userMail = new MailMessage(myEmail, msg.Email)
                {
                    Subject = "Your message has been received",
                    Body = $"Hello {msg.Name},\n\nThank you for contacting us. " +
                           $"Your message has been sent successfully. We will contact you in short time.\n\n"
                };
                client.Send(userMail);

                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = "Error: " + ex.Message });
            }
        }
    }
}