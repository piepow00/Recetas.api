using MediatR;
using Recetas.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Recetas.Application.Commands
{
    public class ActualizarEstadoRecetaCommand : IRequest<bool>
    {
        public int Id { get; set; }
        public string Indicaciones { get; set; }
        public EstadoReceta NuevoEstado { get; set; }
    }
}
