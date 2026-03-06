using MediatR;
using Recetas.Application.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Recetas.Application.Queries
{
    public class ObtenerRecetasByPacienteQuery : IRequest<List<RecetaDto>>
    {
        public int Id { get; set; }
    }
}
