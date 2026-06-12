using GabinetStomatologiczny.Data;
using GabinetStomatologiczny.DTOs.Auth;
using GabinetStomatologiczny.Models;
using GabinetStomatologiczny.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace GabinetStomatologiczny.Controllers.Api
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly GabinetContext _context;
        private readonly IPasswordService _passwordService;
        private readonly IJwtService _jwtService;

        public AuthController(GabinetContext context, IPasswordService passwordService, IJwtService jwtService)
        {
            _context = context;
            _passwordService = passwordService;
            _jwtService = jwtService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterRequestDto request)
        {
            if (!IsRoleAllowed(request.Role))
                return BadRequest(new { message = "Nieznana rola" });

            var exists = await _context.AppUsers.AnyAsync(u => u.Username == request.Username);
            if (exists)
                return BadRequest(new { message = "Użytkownik już istnieje" });

            if (request.Role == AppRole.Patient && request.PacjentId is null)
                return BadRequest(new { message = "PacjentId jest wymagane dla roli Pacjent" });

            if (request.Role == AppRole.Doctor && request.LekarzId is null)
                return BadRequest(new { message = "LekarzId jest wymagane dla roli Lekarz" });

            var user = new AppUser
            {
                Username = request.Username,
                PasswordHash = _passwordService.HashPassword(request.Password),
                Role = request.Role,
                PacjentId = request.PacjentId,
                LekarzId = request.LekarzId
            };

            _context.AppUsers.Add(user);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(Register), new { id = user.Id }, new { user.Id, user.Username, user.Role });
        }

        [HttpPost("login")]
        public async Task<ActionResult<AuthResponseDto>> Login(LoginRequestDto request)
        {
            var user = await _context.AppUsers.FirstOrDefaultAsync(u => u.Username == request.Username);
            if (user is null || !_passwordService.VerifyPassword(request.Password, user.PasswordHash))
                return Unauthorized(new { message = "Niepoprawny login lub hasło" });

            var token = _jwtService.GenerateToken(user.Username, user.Role);

            return Ok(new AuthResponseDto
            {
                Username = user.Username,
                Role = user.Role,
                Token = token
            });
        }

        private static bool IsRoleAllowed(string role)
        {
            return role is AppRole.Admin or AppRole.Receptionist or AppRole.Doctor or AppRole.Patient;
        }
    }
}
