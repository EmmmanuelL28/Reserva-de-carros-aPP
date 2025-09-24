using ReservaCarrosApp.Data;
using ReservaCarrosApp.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReservaCarrosApp.Controllers
{
    internal class ClientesController
    {
        public List<Cliente> Listar()
        {
            using (var db = new AppDbContext())
                return db.Clientes.AsNoTracking()
                                  .OrderByDescending(c => c.Id)
                                  .ToList();
        }

        //Busca por nombre o email. Si no hay filtro, devuelve todos
        public List<Cliente> Buscar(string filtro)
        {
            using (var db = new AppDbContext())
            {
                var q = db.Clientes.AsNoTracking().AsQueryable();
                if (!string.IsNullOrWhiteSpace(filtro))
                {
                    filtro = filtro.Trim();
                    q = q.Where(c => (c.Nombre ?? "").Contains(filtro) ||
                                     (c.Email ?? "").Contains(filtro));
                }
                return q.OrderByDescending(c => c.Id).ToList();
            }
        }

        public Cliente Get(int id)
        {
            using (var db = new AppDbContext())
                return db.Clientes.Find(id);
        }

        /// Crea o actualiza; devuelve el Id resultante.
        public int Guardar(Cliente c)
        {
            using (var db = new AppDbContext())
            {
                if (c.Id == 0) db.Clientes.Add(c);
                else db.Entry(c).State = EntityState.Modified;
                db.SaveChanges();
                return c.Id;
            }
        }

        public void Eliminar(int id)
        {
            using (var db = new AppDbContext())
            {
                var e = db.Clientes.Find(id);
                if (e != null) { db.Clientes.Remove(e); db.SaveChanges(); }
            }
        }
    }
}
