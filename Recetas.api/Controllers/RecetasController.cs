using MediatR;
using Recetas.api.Servicio;
using Recetas.Application.Commands;
using Recetas.Application.Queries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;

namespace Recetas.api.Controllers
{
    [JwtAuthorize]
    [RoutePrefix("api/recetas")]
    public class RecetasController : ApiController
    {
        private readonly IMediator _mediator;

        public RecetasController(IMediator mediator)
        {
            _mediator = mediator;
        }


        [HttpGet]
        [Route("ObtenerRecetas")]
        public async Task<IHttpActionResult> ObtenerRecetas()
        {
            var result = await _mediator.Send(
                new ObtenerRecetasQuery { });

            if (result == null)
                return NotFound();

            return Ok(result);
        }

        [HttpDelete]
        [Route("EliminarByid")]
        public async Task<IHttpActionResult> EliminarReceta(EliminarRecetaCommand command)
        {
            var id = await _mediator.Send(command);
            return Ok(id);
        }

        [HttpPut]
        [Route("ActualizarEstadoRecetaByid")]
        public async Task<IHttpActionResult> ActualizarEstado(int id, ActualizarEstadoRecetaCommand command)
        {
            if (id != command.Id)
                return BadRequest("Id no coincide");

            var result = await _mediator.Send(command);

            if (!result)
                return NotFound();

            return Ok(result);
        }

        [HttpGet]
        [Route("ObtenerRecetasPorPaciente/{id:int}")]
        public async Task<IHttpActionResult> ObtenerRecetasByPaciente(int id)
        {
            var result = await _mediator.Send(
                new ObtenerRecetasByPacienteQuery { Id = id });

            if (result == null)
                return NotFound();

            return Ok(result);
        }
    }
}