using Recetas.Domain.Entities;
using Recetas.Domain.Interface;
using Recetas.Infrastructure.Context;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Recetas.Infrastructure.Repository
{
    public class RecetasRepository : IRecetasRepository
    {
        private readonly RecetasDbContext _context;

        public RecetasRepository(RecetasDbContext context)
        {
            _context = context;
        }
        public void Add(Receta receta)
        {
            _context.Recetas.Add(receta);
        }

        public async Task<IEnumerable<Receta>> GetAll()
        {
            return await _context.Recetas.ToListAsync();
        }

        public async Task<IEnumerable<Receta>> GetByPaciente(int id)
        {
            return await _context.Recetas.Where(w => w.PacienteId == id).ToListAsync();
        }


        public async Task<Receta> GetById(int id)
        {
            return await _context.Recetas.FindAsync(id);
        }

        public void Save()
        {
            _context.SaveChanges();
        }

        public async Task Update(Receta recetas)
        {
            _context.Entry(recetas).State = System.Data.Entity.EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        public void Delete(int id)
        {
            var persona = _context.Recetas.Find(id);
            if (persona != null)
                _context.Recetas.Remove(persona);
            _context.SaveChanges();
        }
    }
}
