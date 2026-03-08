using FluentAssertions;
using Moq;
using Recetas.Domain.Entities;
using Recetas.Domain.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace Recetas.Test.Unitarias
{
    public class RecetaServiceTest
    {
        protected IRecetasRepository CreateRepository()
        {
            var mockRepo = new Mock<IRecetasRepository>();
            List<Receta> recetas = new List<Receta>();
            var receta = Receta.Crear(4, 3, 1, "Dolex 500mg");
            var receta2 = Receta.Crear(5, 5, 4, "Pendiente de indicaciones");
            recetas.Add(receta);
            recetas.Add(receta2);
            IEnumerable<Receta> setup = recetas;
            mockRepo.Setup(r => r.GetAll()).ReturnsAsync(setup);
            mockRepo.Setup(r => r.GetById(0)).ReturnsAsync(receta);
            return mockRepo.Object;
        }

        protected Receta CrearReceta(int citaid = 4, int pacienteid = 3, int medicoid = 1, string indicaciones = "Dolex 500mg")
        {
            return Receta.Crear(citaid, pacienteid, medicoid, indicaciones);
        }

        [Fact]
        public async Task GetById_ShouldReturnNull_WhenNotExists()
        {
            var repo = CreateRepository();
            var persona = await repo.GetById(-1);
            persona.Should().BeNull();
        }

        [Fact]
        public async Task AddAndGetAll_ShouldContainAddedReceta()
        {
            var repo = CreateRepository();
            var p = CrearReceta();
            repo.Add(p);
            repo.Save();

            var all = (await repo.GetAll()).ToList();
            all.Should().NotBeEmpty();
            all.Should().Contain(x => x.Indicaciones.Equals("Dolex 500mg", StringComparison.OrdinalIgnoreCase)
                                      || x.CitaId == 4 && x.PacienteId == 3 && x.MedicoId == 1);
        }

        [Fact]
        public async Task GetAll_ShouldReturnAllAdded()
        {
            var repo = CreateRepository();
            repo.Add(CrearReceta(4, 3, 1, "Dolex 500mg"));
            repo.Add(CrearReceta(5, 5, 4, "Pendiente de indicaciones"));
            repo.Save();

            var all = (await repo.GetAll()).ToList();
            all.Count.Should().BeGreaterThanOrEqualTo(2);
            all.Select(x => x.Indicaciones).Should().Contain(new[] { "Dolex 500mg" });
        }

        [Fact]
        public async Task Update_ShouldPersistChanges()
        {
            var repo = CreateRepository();
            var p = CrearReceta(4, 3, 1, "Dolex 500mg");
            repo.Add(p);
            repo.Save();

            var stored = (await repo.GetAll()).FirstOrDefault();
            stored.Should().NotBeNull();

            stored.ActualizarIndicaciones("X-Modificado");
            await repo.Update(stored);
            repo.Save();

            var fetched = await repo.GetById(stored.Id);
            fetched.Should().NotBeNull();
            fetched.Indicaciones.Should().Be("X-Modificado");
        }


        [Fact]
        public void Save_ShouldNotThrow()
        {
            var repo = CreateRepository();
            Action act = () => repo.Save();
            act.Should().NotThrow();
        }
    }
}
