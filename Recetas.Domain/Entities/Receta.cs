using Recetas.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Recetas.Domain.Entities
{
    public class Receta
    {
        public int Id { get; set; }
        public int CitaId { get; set; }
        public int PacienteId { get; set; }
        public int MedicoId { get; set; }
        public DateTime FechaCreacion { get; set; }
        public string Indicaciones { get; set; }
        public EstadoReceta Estado { get; set; }
        public void ActualizarEstado(EstadoReceta nuevoEstado)
        {
            Estado = nuevoEstado;
        }
        public void ActualizarIndicaciones(string nuevasIndicaciones)
        {
            Indicaciones = nuevasIndicaciones;
        }

        public static Receta Crear(int citaId, int pacienteId, int medicoId, string indicaciones)
        {
            return new Receta
            {
                CitaId = citaId,
                PacienteId = pacienteId,
                MedicoId = medicoId,
                FechaCreacion = DateTime.Now,
                Indicaciones = indicaciones,
                Estado = EstadoReceta.Activa
            };
        }
    }
}
