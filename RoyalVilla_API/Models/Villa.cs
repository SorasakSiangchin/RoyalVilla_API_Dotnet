using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace RoyalVilla_API.Models
{
    public class Villa
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public required string Name { get; set; }
        public string? Details { get; set; }
        public double Rate { get; set; }

        [Comment("พื้นที่ของวิลล่า")]
        public int Sqft { get; set; }

        [Comment("จำนวนคนที่พักได้สูงสุด")]
        public int Occupancy { get; set; }
        public string? ImageUrl { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public DateTime? UpdatedDate { get; set; }
        public ICollection<VillaAmenities>? Amenities { get; set; }
    }
}
