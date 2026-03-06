using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Recetas.Application.Commands
{
    public class EliminarRecetaCommand : IRequest<string>
    {
        public int Id { get; set; }
    }
}
