using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GabinetStomatologiczny.Models
{
    public class Usluga
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Nazwa usługi jest wymagana")]
        [Display(Name = "Nazwa Usługi")]
        public string? Nazwa { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "Cena")]
        public decimal Cena { get; set; }

        public virtual ICollection<Wizyta> Wizyty { get; set; } = new List<Wizyta>();
    }
}
