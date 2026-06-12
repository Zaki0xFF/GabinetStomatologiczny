using System.ComponentModel.DataAnnotations;

namespace GabinetStomatologiczny.DTOs.Auth
{
    public class RegisterRequestDto
    {
        [Required]
        [MaxLength(64)]
        public string Username { get; set; } = string.Empty;

        [Required]
        [MinLength(6)]
        public string Password { get; set; } = string.Empty;

        [Required]
        public string Role { get; set; } = "Pacjent";

        public int? PacjentId { get; set; }
        public int? LekarzId { get; set; }
    }
}
