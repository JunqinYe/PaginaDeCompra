namespace PaginaDeCompra.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Pedido : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Pedidoes",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Importe = c.Double(nullable: false),
                        Estado = c.String(nullable: false, maxLength: 30),
                        FechaPedido = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id);
            
            AddColumn("dbo.Productoes", "Pedido_Id", c => c.Int());
            CreateIndex("dbo.Productoes", "Pedido_Id");
            AddForeignKey("dbo.Productoes", "Pedido_Id", "dbo.Pedidoes", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Productoes", "Pedido_Id", "dbo.Pedidoes");
            DropIndex("dbo.Productoes", new[] { "Pedido_Id" });
            DropColumn("dbo.Productoes", "Pedido_Id");
            DropTable("dbo.Pedidoes");
        }
    }
}
