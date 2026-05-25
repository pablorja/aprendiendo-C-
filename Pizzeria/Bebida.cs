using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EjercicioPizzeria.Pizzeria
{
    public class Bebida : Producto
    {
        public bool EsGaseosa { get; private set; }

        public Bebida(string nombre, double precio, bool esGaseosa) : base(nombre, precio)
        {
            EsGaseosa = esGaseosa;
        }
    }
}
