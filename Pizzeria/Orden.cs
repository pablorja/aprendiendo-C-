using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EjercicioPizzeria.Pizzeria
{
    public class Orden
    {
        public int Numero { get; private set; }
        public Cliente Cliente { get; private set; }
        public Repartidor Repartidor { get; private set; }
        public List<Producto> Productos { get; private set; }

        public Orden(int numero, Cliente cliente, Repartidor repartidor)
        {
            Numero = numero;
            Cliente = cliente;
            Repartidor = repartidor;
            Productos = new List<Producto>();
        }

        public void AgregarProducto(Producto producto)
        {
            Productos.Add(producto);
        }

        public void MostrarOrden()
        {
            Console.WriteLine($"Orden #{Numero}");
            Console.WriteLine($"Repartidor: {Repartidor.ObtenerNombre()}");

            double precioTotal = 0;

            foreach (var producto in Productos)
            {
                Console.WriteLine(producto.ObtenerNombre() + ": " + producto.ObtenerPrecio());
                precioTotal += producto.ObtenerPrecio();
            }
            Console.WriteLine($"Total: {precioTotal}");
        }
    }
}
