namespace Recetas.Infrastructure.Migrations
{
    using Recetas.Domain.Enums;
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class InitialCreate : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Recetas",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        CitaId = c.Int(nullable: false),
                        PacienteId = c.Int(nullable: false),
                        MedicoId = c.Int(nullable: false),
                        FechaCreacion = c.DateTime(nullable: false),
                        Indicaciones = c.String()
                })
                .PrimaryKey(t => t.Id);
            
        }
        
        public override void Down()
        {
            DropTable("dbo.Recetas");
        }
    }
}
