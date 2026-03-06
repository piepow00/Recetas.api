using MediatR;
using Recetas.Application.Dtos;
using Recetas.Application.Queries;
using Recetas.Domain.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Recetas.Application.Handlers
{
    public class ObtenerRecetasQueryHandler : IRequestHandler<ObtenerRecetasQuery, List<RecetaDto>>
    {
        private readonly IRecetasRepository _repository;

        public ObtenerRecetasQueryHandler(IRecetasRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<RecetaDto>> Handle(
            ObtenerRecetasQuery request,
            CancellationToken cancellationToken)
        {
            var Recetas = await _repository.GetAll();

            if (Recetas == null)
                return null;
            var result = Recetas.Select(c => new RecetaDto
            {
                Id = c.Id,
                MedicoId = c.MedicoId,
                PacienteId = c.PacienteId,
                CitaId = c.CitaId,
                FechaCreacion = c.FechaCreacion,
                Indicaciones = c.Indicaciones,
                EstadoReceta = c.Estado
            }).ToList();
            return result;
        }
    }
}
