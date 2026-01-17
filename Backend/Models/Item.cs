using System.ComponentModel.DataAnnotations;

namespace InventoryHub.Backend.Models
{
    public class Item
    {
        public int Id { get; set; }

        [Required]
        [StringLength(150, MinimumLength = 1)]
        public string? Name { get; set; }

        [Range(0, int.MaxValue)]
        public int Quantity { get; set; }

        [StringLength(500)]
        public string? Description { get; set; }
    }
}
