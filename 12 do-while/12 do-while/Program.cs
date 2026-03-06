double numero;
double suma = 0;
do
{
   Console.WriteLine($"Ingrese el número: ");
    numero = double.Parse(Console.ReadLine());
    suma = numero + suma;
    Console.WriteLine("Si desea salir presione 0");
} while (numero != 0);
Console.WriteLine($"La suma de los números ingresados es: {suma}");