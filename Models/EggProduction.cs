using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Poultry
{
    public class EggProduction
    {
        [Key]
        public int Id { get; set; }
        [Required]
        [DataType(DataType.Date)]
        public DateTime Date { get; set; }
        [Required]
        [Range(0,1000, ErrorMessage ="Egg count must be between 0 and 1000")]
        public int EggsCollected { get; set; }
        [ForeignKey("Chicken")]
        public int ChickenId { get; set; }
        public virtual Chicken Chicken { get; set; }
    }
}