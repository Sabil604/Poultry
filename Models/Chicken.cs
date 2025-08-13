using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Poultry
{
    public class Chicken
    {
        [Key]
        public int Id { get; set; }
        [Required(ErrorMessage ="Breed is required")]
        [StringLength(50)]
        public string Breed { get; set; }
        [Range(0,200, ErrorMessage ="Age must be 0 to 200 weeks")]
        public int AgeInWeeks { get; set; }
        public bool IsHealthy { get; set; }

        public virtual ICollection<EggProduction> EggProductions { get; set; }
    }
}