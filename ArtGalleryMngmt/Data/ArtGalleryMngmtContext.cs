using System.Data.Entity;
using ArtGalleryMngmt.Models;

namespace ArtGalleryMngmt.Data
{
    public class ArtGalleryMngmtContext : DbContext
    {
        public ArtGalleryMngmtContext() : base("name=GalleryDB")
        {
            // Disable proxy creation (fixes .DynamicProxies issue)
            this.Configuration.ProxyCreationEnabled = false;
            this.Configuration.LazyLoadingEnabled = false;
        }

        public DbSet<Artist> Artists { get; set; }
        public DbSet<Artwork> Artworks { get; set; }
    }
}
