using MediatR;
using Recetas.Application.Commands;
using Recetas.Application.Dtos;
using Recetas.Application.Handlers;
using Recetas.Application.Queries;
using Recetas.Domain.Interface;
using Recetas.Infrastructure.Context;
using Recetas.Infrastructure.Repository;
using System.Collections.Generic;
using System.Web.Http;
using Unity;
using Unity.Lifetime;
using Unity.WebApi;

namespace Recetas.api
{
    public static class UnityConfig
    {
        public static void Register(HttpConfiguration config)
        {
            var container = new UnityContainer();

            #region DbContext
            container.RegisterType<RecetasDbContext>(
                new HierarchicalLifetimeManager());
            #endregion
            #region Repository
            container.RegisterType<IRecetasRepository, RecetasRepository>(
                new HierarchicalLifetimeManager());
            #endregion

            #region Handler
            container.RegisterType<
                IRequestHandler<ObtenerRecetasQuery, List<RecetaDto>>,
                ObtenerRecetasQueryHandler>();

            container.RegisterType<
                IRequestHandler<EliminarRecetaCommand, string>,
                EliminarRecetaCommandHandler>();

            container.RegisterType<
               IRequestHandler<ActualizarEstadoRecetaCommand, bool>,
               ActualizarEstadoRecetaCommandHandler>();

            container.RegisterType<
                IRequestHandler<ObtenerRecetasByPacienteQuery, List<RecetaDto>>,
                ObtenerRecetasByPacienteQueryHandler>();

            //container.RegisterType<
            //    IRequestHandler<ObtenerPersonasQuery, List<PersonaDto>>,
            //    ObtenerPersonasQueryHandler>();

            #endregion

            #region MediatR
            container.RegisterType<IMediator, Mediator>();
            #endregion

            container.RegisterFactory<ServiceFactory>(c =>
                new ServiceFactory(t => c.Resolve(t)));

            config.DependencyResolver =
                new UnityDependencyResolver(container);
        }
    }
}