namespace Recetas.Infrastructure.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class EstadoCitaCreate : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Recetas", "Estado", c => c.Int(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Recetas", "Estado");
        }
    }
}
