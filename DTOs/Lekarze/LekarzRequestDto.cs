using System.ComponentModel.DataAnnotations;

namespace GabinetStomatologiczny.DTOs.Lekarze
{
    public class LekarzRequestDto
    {
        [Required]
        public string ImieNazwisko { get; set; } = string.Empty;

        [Required]
        public string Specjalizacja { get; set; } = string.Empty;
    }
}
