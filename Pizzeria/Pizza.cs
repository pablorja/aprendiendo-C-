using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EjercicioPizzeria.Pizzeria
{
    public class Pizza : Producto
    {
        public string Tamaño { get; private set; }

        public Pizza(string nombre, double precio, string tamaño) : base(nombre, precio)
        {
            Tamaño = tamaño;
        }
    }
}
