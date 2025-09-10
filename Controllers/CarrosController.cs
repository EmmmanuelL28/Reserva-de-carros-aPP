using ReservaCarrosApp.Models;
using ReservaCarrosApp.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReservaCarrosApp.Controllers
{
    internal class CarrosController
    {
        private readonly CarroService _service = new CarroService();

        public List<Carro> Listar(bool soloDisponiblesParaClientes)
            => soloDisponiblesParaClientes ? _service.ListarDisponibles() : _service.Listar();

        public void Crear(Carro c) { Authorization.Require(RoleType.Admin); _service.Crear(c); }
        public void Actualizar(Carro c) { Authorization.Require(RoleType.Admin); _service.Actualizar(c); }
        public void Eliminar(int id) { Authorization.Require(RoleType.Admin); _service.Eliminar(id); }
    }
}
