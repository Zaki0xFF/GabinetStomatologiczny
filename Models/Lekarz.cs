using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace GabinetStomatologiczny.Models
{
    public class Lekarz
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Imię i nazwisko jest wymagane")]
        [Display(Name = "Imię i Nazwisko")]
        public string? ImieNazwisko { get; set; }

        [Required(ErrorMessage = "Specjalizacja jest wymagana")]
        [Display(Name = "Specjalizacja")]
        public string? Specjalizacja { get; set; }

        public virtual ICollection<Wizyta> Wizyty { get; set; } = new List<Wizyta>();
    }
}
