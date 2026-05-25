using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EjercicioPizzeria.Pizzeria
{
    public class Cliente
    {
        public string Nombre { get; private set; }
        public List<Orden> Ordenes { get; private set; }

        public Cliente(string nombre)
        {
            Nombre = nombre;
            Ordenes = new List<Orden>();
        }

        public void AgregarOrden(Orden orden)
        {
            Ordenes.Add(orden);
        }
    }
}
