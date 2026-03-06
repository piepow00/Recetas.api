using MediatR;
using Recetas.Application.Commands;
using Recetas.Domain.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Recetas.Application.Handlers
{
    public class EliminarRecetaCommandHandler : IRequestHandler<EliminarRecetaCommand, string>
    {
        private readonly IRecetasRepository _repository;

        public EliminarRecetaCommandHandler(IRecetasRepository repository)
        {
            _repository = repository;
        }

        public Task<string> Handle(EliminarRecetaCommand request, CancellationToken cancellationToken)
        {
            _repository.Delete(request.Id);
            _repository.Save();

            return Task.FromResult("Registro Eliminado");
        }
    }
}
