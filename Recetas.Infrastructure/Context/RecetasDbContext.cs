using Recetas.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Recetas.Infrastructure.Context
{
    public class RecetasDbContext : DbContext
    {
        public RecetasDbContext()
            : base("RecetasDb") { }

        public DbSet<Receta> Recetas { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Receta>();

            base.OnModelCreating(modelBuilder);
        }
    }
}
