namespace ArtGalleryMngmt.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class InitialCreate : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Artists",
                c => new
                    {
                        ArtistId = c.Int(nullable: false, identity: true),
                        Name = c.String(),
                        Bio = c.String(),
                        PortraitUrl = c.String(),
                    })
                .PrimaryKey(t => t.ArtistId);
            
            CreateTable(
                "dbo.Artworks",
                c => new
                    {
                        ArtworkId = c.Int(nullable: false, identity: true),
                        Title = c.String(),
                        Description = c.String(),
                        Medium = c.String(),
                        Price = c.Decimal(nullable: false, precision: 18, scale: 2),
                        ArtistId = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.ArtworkId)
                .ForeignKey("dbo.Artists", t => t.ArtistId, cascadeDelete: true)
                .Index(t => t.ArtistId);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Artworks", "ArtistId", "dbo.Artists");
            DropIndex("dbo.Artworks", new[] { "ArtistId" });
            DropTable("dbo.Artworks");
            DropTable("dbo.Artists");
        }
    }
}
