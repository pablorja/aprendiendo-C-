using EjercicioPizzeria.Pizzeria;

Console.WriteLine("===== SISTEMA PIZZERIA =====");
Console.Write("\nIngrese nombre del cliente: ");

string nombreCliente = Console.ReadLine();

Cliente cliente = new Cliente(nombreCliente);
Repartidor repartidor = new Repartidor("Pedro");

Orden orden = new Orden(1, cliente, repartidor);

int opcion = -1;

while (opcion != 0)
{
    Console.WriteLine("\n===== MENU =====");
    Console.WriteLine("1. Agregar Pizza");
    Console.WriteLine("2. Agregar Bebida");
    Console.WriteLine("3. Mostrar Factura");
    Console.WriteLine("0. Salir");
    Console.Write("\nSeleccione una opcion: ");
    opcion = Convert.ToInt32(Console.ReadLine());

    switch (opcion)
    {
        case 1:

            Console.Write("\nNombre pizza: ");
            string nombrePizza = Console.ReadLine();
            Console.Write("Precio pizza: ");
            double precioPizza = Convert.ToDouble(Console.ReadLine());
            Console.Write("Tamaño pizza: ");
            string tamaño = Console.ReadLine();
            Pizza pizza = new Pizza(nombrePizza, precioPizza, tamaño);
            orden.AgregarProducto(pizza);
            Console.WriteLine("Pizza agregada.");
            break;
        case 2:

            Console.Write("\nNombre bebida: ");
            string nombreBebida = Console.ReadLine();
            Console.Write("Precio bebida: ");
            double precioBebida = Convert.ToDouble(Console.ReadLine());
            Bebida bebida = new Bebida(nombreBebida, precioBebida, true);
            orden.AgregarProducto(bebida);
            Console.WriteLine("Bebida agregada.");
            break;

        case 3:
            orden.MostrarOrden();
            break;

        case 0:
            Console.WriteLine("\nSaliendo...");
            break;

        default:
            Console.WriteLine("\nOpcion invalida.");
            break;
    }
}