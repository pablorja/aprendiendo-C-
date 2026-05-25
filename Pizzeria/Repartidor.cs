using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EjercicioPizzeria.Pizzeria
{
    public class Repartidor
    {
        public string Nombre { get; private set; }
        public List<Orden> Ordenes { get; private set; }

        public Repartidor(string nombre)
        {
            Nombre = nombre;
            Ordenes = new List<Orden>();
        }

        public string ObtenerNombre()
        {
            return Nombre;
        }

        public void AsignarOrden(Orden orden)
        {
            Ordenes.Add(orden);
        }

        public void EntregarOrden(Orden orden)
        {
            Ordenes.Remove(orden);
        }
    }
}
