using System;
using System.ComponentModel.DataAnnotations;

namespace GabinetStomatologiczny.Models
{
    public class Wizyta
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Data Wizyty")]
        [DataType(DataType.DateTime)]
        public DateTime Data { get; set; }

        [Display(Name = "Opis Leczenia")]
        public string? OpisLeczenia { get; set; }

        [Display(Name = "Pacjent")]
        public int PacjentId { get; set; }
        public virtual Pacjent? Pacjent { get; set; }

        [Display(Name = "Lekarz")]
        public int LekarzId { get; set; }
        public virtual Lekarz? Lekarz { get; set; }

        [Display(Name = "Usługa")]
        public int UslugaId { get; set; }
        public virtual Usluga? Usluga { get; set; }
    }
}
