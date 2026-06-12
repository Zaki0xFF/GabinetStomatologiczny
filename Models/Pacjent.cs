using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace GabinetStomatologiczny.Models
{
    public class Pacjent
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Imię i nazwisko jest wymagane")]
        [Display(Name = "Imię i Nazwisko")]
        public string? ImieNazwisko { get; set; }

        [Required(ErrorMessage = "Numer telefonu jest wymagany")]
        [Display(Name = "Telefon")]
        public string? Telefon { get; set; }

        public virtual ICollection<Wizyta> Wizyty { get; set; } = new List<Wizyta>();
    }
}
