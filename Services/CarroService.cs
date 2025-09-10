using ReservaCarrosApp.Data;
using ReservaCarrosApp.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace ReservaCarrosApp.Services
{
    public class CarroService
    {
        public List<Carro> Listar()
        {
            using (var db = new AppDbContext())
                return db.Carros.OrderBy(c => c.Marca).ThenBy(c => c.Modelo).ToList();
        }
        public List<Carro> ListarDisponibles()
        {
            using (var db = new AppDbContext())
                return db.Carros.Where(c => c.Estado == "Disponible")
                                .OrderBy(c => c.Marca).ThenBy(c => c.Modelo).ToList();
        }
        public void Crear(Carro c)
        {
            using (var db = new AppDbContext()) { db.Carros.Add(c); db.SaveChanges(); }
        }
        public void Actualizar(Carro c)
        {
            using (var db = new AppDbContext()) { db.Entry(c).State = EntityState.Modified; db.SaveChanges(); }
        }
        public void Eliminar(int id)
        {
            using (var db = new AppDbContext())
            {
                var e = db.Carros.Find(id);
                if (e != null) { db.Carros.Remove(e); db.SaveChanges(); }
            }
        }
    }
}