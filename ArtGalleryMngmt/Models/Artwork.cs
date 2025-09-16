using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ArtGalleryMngmt.Models
{
    public class  Artwork
    {
        [Key]
        public int ArtworkId { get; set; }

        [Required]
        [StringLength(100)]
        public string Title { get; set; }

        public string Description { get; set; }

        [StringLength(255)]
        public string ImageUrl { get; set; } // Ensure this exists

        // Foreign key
        public int ArtistId { get; set; }

        // Navigation property
        public virtual Artist Artist { get; set; }
    }
}
