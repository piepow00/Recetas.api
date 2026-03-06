using MediatR;
using Recetas.Application.Commands;
using Recetas.Domain.Entities;
using Recetas.Domain.Enums;
using Recetas.Domain.Events;
using Recetas.Domain.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Recetas.Application.Handlers
{
    public class ActualizarEstadoRecetaCommandHandler : IRequestHandler<ActualizarEstadoRecetaCommand, bool>
    {
        private readonly IRecetasRepository _repository;

        public ActualizarEstadoRecetaCommandHandler(IRecetasRepository repository)
        {
            _repository = repository;
        }

        public async Task<bool> Handle(
            ActualizarEstadoRecetaCommand request,
            CancellationToken cancellationToken)
        {
            Receta cita = await _repository.GetById(request.Id);

            if (cita == null)
                return false;

            cita.ActualizarEstado(request.NuevoEstado);
            cita.ActualizarIndicaciones(request.Indicaciones);

            await _repository.Update(cita);

            return true;
        }
    }
}
