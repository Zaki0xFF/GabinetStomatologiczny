using System;
using System.ComponentModel.DataAnnotations;

namespace GabinetStomatologiczny.DTOs.Wizyty
{
    public class WizytaRequestDto
    {
        [Required]
        public DateTime Data { get; set; }

        public string? OpisLeczenia { get; set; }

        [Required]
        public int PacjentId { get; set; }

        [Required]
        public int LekarzId { get; set; }

        [Required]
        public int UslugaId { get; set; }
    }
}
