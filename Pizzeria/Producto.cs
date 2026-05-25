using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EjercicioPizzeria.Pizzeria
{
    public class Producto
    {
        public string Nombre { get; protected set; }
        public double Precio { get; protected set; }

        public Producto(string nombre,double precio)
        {
            Nombre = nombre;
            Precio = precio;
        }

        public string ObtenerNombre()
        {
            return Nombre;
        }

        public double ObtenerPrecio()
        {
            return Precio;
        }
    }
}
