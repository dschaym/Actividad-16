int numero = 1;
do
{
    if (numero % 2 == 0)
    {
        Console.WriteLine($"{numero} par");
    }
    else
    {
        Console.WriteLine($"{numero} impar");
    }
    numero++;
}
while (numero <= 20);
