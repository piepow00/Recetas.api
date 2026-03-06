using Recetas.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Recetas.Application.Dtos
{
    public class RecetaDto
    {
        public int Id { get; set; }
        public int CitaId { get; set; }
        public int PacienteId { get; set; }
        public int MedicoId { get; set; }
        public DateTime FechaCreacion { get; set; }
        public string Indicaciones { get; set; }
        public EstadoReceta EstadoReceta { get; set; }
    }
}
