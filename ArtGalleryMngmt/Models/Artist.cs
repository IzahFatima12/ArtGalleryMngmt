using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ArtGalleryMngmt.Models
{
    public class Artist
    {
        public int ArtistId { get; set; }
        public string Name { get; set; }
        public string Bio { get; set; }
        public string PortraitUrl { get; set; }
        public virtual ICollection<Artwork> Artworks { get; set; } = new List<Artwork>();
    }
}