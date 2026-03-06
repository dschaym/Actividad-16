double numero;
double suma = 0;
int contador = 0;
do
{
    Console.Write("Ingrese un número (0 para terminar): ");
    numero = double.Parse(Console.ReadLine());
    suma = numero + suma;
    contador++;
} while (numero != 0);
Console.WriteLine($"La suma de los números ingresados es: {suma}");
Console.WriteLine($"Usted ingresó {contador} números");