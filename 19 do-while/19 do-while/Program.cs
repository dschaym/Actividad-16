int numero;
int i = 1;
Console.Write("Ingresa un número: ");
numero = int.Parse(Console.ReadLine());
do
{
    Console.WriteLine($"{numero} x {i}  = {numero * i}");
    i++;
}
while (i <= 10);