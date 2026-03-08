using Recetas.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Recetas.Domain.Interface
{
    public interface IRecetasRepository
    {
        Task<Receta> GetById(int id);
        Task<IEnumerable<Receta>> GetAll();
        Task<IEnumerable<Receta>> GetByPaciente(int id);
        Task Update(Receta receta);
        void Save();
        void Delete(int id);
        void Add(Receta receta);
    }
}
