using System.ComponentModel.DataAnnotations;


namespace Poultry
{
    public class FeedStock
    {
        [Key]
        public int Id { get; set; }
        [Required(ErrorMessage ="Feed type is required")]
        [StringLength(100)]

        public string FeedType { get; set; }
        [Range(0,10000, ErrorMessage ="Quantity must be between 0 and 10000")]
        public int QuantityKg { get; set; }
    }
}