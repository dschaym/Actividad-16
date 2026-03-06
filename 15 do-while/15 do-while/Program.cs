int numero;
do
{
    Console.Write("Ingresa un número positivo: ");
    numero = int.Parse(Console.ReadLine());
} while (numero != 123);
Console.WriteLine("Número válido: " + numero);