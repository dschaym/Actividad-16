int numero;
int suma = 0;
int cantidad = 0;
do
{
    Console.Write("Ingresa un número (0 para terminar): ");
    numero = int.Parse(Console.ReadLine());
    if (numero != 0)
    {
        suma += numero;
        cantidad++;
    }
} while (numero != 0);
Console.WriteLine("Suma total: " + suma);
Console.WriteLine("Cantidad de números: " + cantidad);
if (cantidad > 0)
{
    Console.WriteLine("Promedio: " + (suma / cantidad));
}
else
{
    Console.WriteLine("Promedio: 0");
}