using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using shinycars.Models;
using shinycars.Models.DTOs;
using shinycars.Services;

namespace shinycars.Controllers
{
    [Route("users")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly ShinycarsContext _context;
        private readonly PasswordHasher _passwordHasher;

        public UsersController(ShinycarsContext context, PasswordHasher passwordHasher)
        {
            _context = context;
            _passwordHasher = passwordHasher;
        }
        [EnableRateLimiting("auth")]
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] NewUserDto newUserDto)
        {
            if (string.IsNullOrWhiteSpace(newUserDto.Username) ||
                string.IsNullOrWhiteSpace(newUserDto.Email) ||
                string.IsNullOrWhiteSpace(newUserDto.Password))
            {
                return StatusCode(400, new { message = "Minden mező kötelező." });
            }

            var username = newUserDto.Username.Trim();
            var email = newUserDto.Email.Trim();

            if (username.Length < 3 || username.Length > 50 || username.Contains('@'))
            {
                return StatusCode(400, new { message = "A felhasználónév 3-50 karakter legyen, és nem tartalmazhat @ jelet." });
            }

            if (email.Length > 100 || !email.Contains('@'))
            {
                return StatusCode(400, new { message = "Érvénytelen e-mail cím." });
            }

            if (newUserDto.Password.Length < 4 || newUserDto.Password.Length > 128)
            {
                return StatusCode(400, new { message = "A jelszó 4-128 karakter legyen." });
            }

            var taken = await _context.Users.AnyAsync(u => u.Username == username || u.Email == email);

            if (taken)
            {
                return StatusCode(409, new { message = "A felhasználónév vagy az e-mail már foglalt." });
            }

            var (hash, salt) = _passwordHasher.HashPassword(newUserDto.Password);

            var user = new User
            {
                Username = username,
                Email = email,
                Password = hash,
                Salt = salt,
                Role = "user",
                IsActive = true,
                CreatedAt = DateTime.Now
            };

            try
            {
                await _context.Users.AddAsync(user);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                return StatusCode(409, new { message = "A felhasználónév vagy az e-mail már foglalt." });
            }

            return StatusCode(201, new { message = "Felvéve", result = user });
        }

        // TODO: login (token)
        // TODO: összes felhasználó listázása (admin)
        // TODO: módosítás és törlés (admin)
    }
}
