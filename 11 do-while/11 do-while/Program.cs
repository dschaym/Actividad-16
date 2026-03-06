int cantidad = 1;
double numero;
double suma = 0;
do
{
    Console.WriteLine($"Ingrese los números {cantidad}");
    numero = double.Parse(Console.ReadLine());
    suma = numero + suma;
    cantidad++;
} while (cantidad <= 5);
Console.WriteLine($"El total de los números ingresados es: {suma}");