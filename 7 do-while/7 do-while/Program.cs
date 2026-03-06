int suma = 1;
int contador = 0;
do
{
    Console.WriteLine(suma);
    contador = suma + contador;
    suma++;
}
while (suma <= 10);
Console.WriteLine($"El total de la suma es de {contador}");