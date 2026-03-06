int opcion;
do
{
    Console.WriteLine("\n--- MENU ---");
    Console.WriteLine("1. Mostrar saludo");
    Console.WriteLine("2. Mostrar número aleatorio");
    Console.WriteLine("0. Salir");
    Console.Write("Elige una opción: ");
    opcion = int.Parse(Console.ReadLine());
    switch (opcion)
    {
        case 1:
            Console.WriteLine("Bienvenido");
            break;
        case 2:
            Random r = new Random();
            Console.WriteLine("Número aleatorio: " + r.Next(101)); //esto es nuevo, no entendí como aplicarlo... aún
            break;
        case 0:
            Console.WriteLine("Saliendo...");
            break;
        default:
            Console.WriteLine("Opción no válida. Intenta de nuevo.");
            break;
    }
} while (opcion != 0);
Console.WriteLine("Fin del programa.");