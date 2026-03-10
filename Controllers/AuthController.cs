using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using MovieTrackerAPI.Data;
using MovieTrackerAPI.Models;
using MovieTrackerAPI.DTOs;

[Route("api/[controller]")]
[ApiController]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly IConfiguration _configuration;

    public AuthController(AppDbContext context, IConfiguration configuration)
    {
        _context = context;
        _configuration = configuration;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(User user)
    {
        if (!user.Email.Contains("@") || !user.Email.Contains("."))
            return BadRequest();

        if (await _context.Users.AnyAsync(u => u.Username == user.Username))
            return BadRequest();

        if (string.IsNullOrEmpty(user.Username) || user.Username.Length < 8)
            return BadRequest();

        string password = user.PasswordHash;
        if (password.Length < 6 || !password.Any(char.IsUpper) || !password.Any(char.IsDigit) || !password.Any(ch => !char.IsLetterOrDigit(ch)))
            return BadRequest();

        _context.Users.Add(user);
        await _context.SaveChangesAsync();
        return Ok();
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto login)
    {
        var user = await _context.Users.FirstOrDefaultAsync(u =>
            u.Username == login.Username && u.PasswordHash == login.Password);

        if (user == null) return Unauthorized();

        var token = CreateToken(user);

        return Ok(new
        {
            token,
            username = user.Username,
            userId = user.Id,
            email = user.Email,
            role = user.Role,
            profilePic = user.ProfilePictureUrl,
            createdDate = user.CreatedDate.ToString("dd.MM.yyyy")
        });
    }

    [HttpDelete("delete-account")]
    public async Task<IActionResult> DeleteAccount([FromBody] DeleteAccountDto model)
    {
        var user = await _context.Users.FindAsync(model.UserId);
        if (user == null || user.PasswordHash != model.Password)
            return BadRequest();

        _context.Users.Remove(user);
        await _context.SaveChangesAsync();
        return Ok();
    }

    [HttpPut("update-profile-pic")]
    public async Task<IActionResult> UpdateProfilePic([FromBody] UpdateProfilePicDto dto)
    {
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Username == dto.Username);
        if (user == null) return NotFound();

        user.ProfilePictureUrl = dto.ProfilePicUrl;
        await _context.SaveChangesAsync();

        return Ok(new { url = user.ProfilePictureUrl });
    }

    private string CreateToken(User user)
    {
        var claims = new List<Claim> {
            new Claim(ClaimTypes.Name, user.Username),
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString())
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration.GetSection("AppSettings:Token").Value!));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha512Signature);

        var token = new JwtSecurityToken(
            claims: claims,
            expires: DateTime.Now.AddDays(1),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
