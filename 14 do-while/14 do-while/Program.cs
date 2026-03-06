int numero;
int mayor = 0;
do
{
    Console.Write("Ingresa un número (0 para terminar): ");
    numero = int.Parse(Console.ReadLine());
    if (numero > mayor)
    {
        mayor = numero;
    }
} while (numero != 0);
Console.WriteLine("El número mayor fue: " + mayor);