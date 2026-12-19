namespace PaginaDeCompra.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class PedidoConUsuario : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Pedidoes", "UserId", c => c.String(maxLength: 128));
            CreateIndex("dbo.Pedidoes", "UserId");
            AddForeignKey("dbo.Pedidoes", "UserId", "dbo.AspNetUsers", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Pedidoes", "UserId", "dbo.AspNetUsers");
            DropIndex("dbo.Pedidoes", new[] { "UserId" });
            DropColumn("dbo.Pedidoes", "UserId");
        }
    }
}
