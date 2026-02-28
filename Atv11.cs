using System;

int num;

Console.WriteLine("Digite valor para verificação");
num = int.Parse(Console.ReadLine());

if (num == 0)
{
    Console.WriteLine("O numero é igual a 0");
}

if (num >= 1)
{
    Console.WriteLine("Positivo");
}

if (num < 0)
{
    Console.WriteLine("Negativo");
}