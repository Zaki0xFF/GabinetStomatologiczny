using System.ComponentModel.DataAnnotations;

namespace GabinetStomatologiczny.DTOs.Pacjenci
{
    public class PacjentRequestDto
    {
        [Required]
        public string ImieNazwisko { get; set; } = string.Empty;

        [Required]
        public string Telefon { get; set; } = string.Empty;
    }
}
