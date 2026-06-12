using System.ComponentModel.DataAnnotations;

namespace GabinetStomatologiczny.DTOs.Uslugi
{
    public class UslugaRequestDto
    {
        [Required]
        public string Nazwa { get; set; } = string.Empty;

        [Range(0, double.MaxValue)]
        public decimal Cena { get; set; }
    }
}
