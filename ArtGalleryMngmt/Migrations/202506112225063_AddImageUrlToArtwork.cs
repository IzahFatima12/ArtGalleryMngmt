namespace ArtGalleryMngmt.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddImageUrlToArtwork : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Artworks", "ImageUrl", c => c.String(maxLength: 255));
            AlterColumn("dbo.Artworks", "Title", c => c.String(nullable: false, maxLength: 100));
            DropColumn("dbo.Artworks", "Medium");
            DropColumn("dbo.Artworks", "Price");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Artworks", "Price", c => c.Decimal(nullable: false, precision: 18, scale: 2));
            AddColumn("dbo.Artworks", "Medium", c => c.String());
            AlterColumn("dbo.Artworks", "Title", c => c.String());
            DropColumn("dbo.Artworks", "ImageUrl");
        }
    }
}
