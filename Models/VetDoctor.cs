using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using VeterinaryClinic.Models;

namespace VeterinaryClinic.Models
{
    public class VetDoctor
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string? Name { get; set; }

        [Required]
        [StringLength(100)]
        public string? Specialty { get; set; }

        // Navigation property
        public virtual ICollection<Pet> Pets { get; set; } = new List<Pet>();
    }
}