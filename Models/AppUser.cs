using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GabinetStomatologiczny.Models
{
    public class AppUser
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(64)]
        public string Username { get; set; } = string.Empty;

        [Required]
        [MaxLength(512)]
        public string PasswordHash { get; set; } = string.Empty;

        [Required]
        [MaxLength(32)]
        public string Role { get; set; } = AppRole.Patient;

        public int? PacjentId { get; set; }
        
        [ForeignKey("PacjentId")]
        public Pacjent? Pacjent { get; set; }

        public int? LekarzId { get; set; }
        
        [ForeignKey("LekarzId")]
        public Lekarz? Lekarz { get; set; }
    }
}
