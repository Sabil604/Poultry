namespace Poultry.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class InitialCreate : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Chickens",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Breed = c.String(nullable: false, maxLength: 50),
                        AgeInWeeks = c.Int(nullable: false),
                        IsHealthy = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.EggProductions",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Date = c.DateTime(nullable: false),
                        EggsCollected = c.Int(nullable: false),
                        ChickenId = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Chickens", t => t.ChickenId, cascadeDelete: true)
                .Index(t => t.ChickenId);
            
            CreateTable(
                "dbo.FeedStocks",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        FeedType = c.String(nullable: false, maxLength: 100),
                        QuantityKg = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Sales",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Product = c.String(nullable: false, maxLength: 50),
                        Quantity = c.Int(nullable: false),
                        Price = c.Decimal(nullable: false, precision: 18, scale: 2),
                        Date = c.DateTime(nullable: false),
                        ChickenId = c.Int(),
                        EggProductionId = c.Int(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Chickens", t => t.ChickenId)
                .ForeignKey("dbo.EggProductions", t => t.EggProductionId)
                .Index(t => t.ChickenId)
                .Index(t => t.EggProductionId);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Sales", "EggProductionId", "dbo.EggProductions");
            DropForeignKey("dbo.Sales", "ChickenId", "dbo.Chickens");
            DropForeignKey("dbo.EggProductions", "ChickenId", "dbo.Chickens");
            DropIndex("dbo.Sales", new[] { "EggProductionId" });
            DropIndex("dbo.Sales", new[] { "ChickenId" });
            DropIndex("dbo.EggProductions", new[] { "ChickenId" });
            DropTable("dbo.Sales");
            DropTable("dbo.FeedStocks");
            DropTable("dbo.EggProductions");
            DropTable("dbo.Chickens");
        }
    }
}
