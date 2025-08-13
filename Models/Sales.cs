using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Poultry
{
    public class Sales
    {
        [Key]
        public int Id { get; set; }
        [Required(ErrorMessage ="Product type is required")]
        [StringLength(50)]
        public string Product { get; set; }
        [Required]
        [Range(1, 100000)]
        public int Quantity { get; set; }
        [Required]
        [Range(0.1, 100000,ErrorMessage ="Price must be greater than 0")]
        public decimal Price { get; set; }
        [Required]
        [DataType(DataType.Date)]
        public DateTime Date { get; set; }
        [ForeignKey("Chicken")]
        public int? ChickenId { get; set; }
        public virtual Chicken Chicken { get; set; }
        [ForeignKey("EggProduction")]
        public int? EggProductionId { get; set; }
        public virtual EggProduction EggProduction { get; set; }
    }
}