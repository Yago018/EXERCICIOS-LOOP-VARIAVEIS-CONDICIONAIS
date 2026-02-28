using System;

int num, i;

Console.WriteLine("Digite o valor");
num = int.Parse(Console.ReadLine());

for (i = 1; i <= num; i++)
{
    if (num % i == 0)
    {
        Console.WriteLine(i);
    }
}