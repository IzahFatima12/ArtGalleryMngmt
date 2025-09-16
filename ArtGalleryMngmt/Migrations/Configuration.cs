namespace ArtGalleryMngmt.Migrations
{
    using System;
    using System.Data.Entity;
    using System.Data.Entity.Migrations;
    using System.Linq;

    internal sealed class Configuration : DbMigrationsConfiguration<ArtGalleryMngmt.Data.ArtGalleryMngmtContext>
    {
        public Configuration()
        {
            AutomaticMigrationsEnabled = false;
            ContextKey = "ArtGalleryMngmt.Data.ArtGalleryMngmtContext";
        }

        protected override void Seed(ArtGalleryMngmt.Data.ArtGalleryMngmtContext context)
        {
            //  This method will be called after migrating to the latest version.

            //  You can use the DbSet<T>.AddOrUpdate() helper extension method
            //  to avoid creating duplicate seed data.
        }
    }
}
