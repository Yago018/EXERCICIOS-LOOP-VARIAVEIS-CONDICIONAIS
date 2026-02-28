using System;

int num, i;
int C = 0;

Console.WriteLine("Digite o valor");
num = int.Parse(Console.ReadLine());

for (i = 1; i <= num; i++)
{
    if (num % i == 0)
    {
        C++;
    }
}
if (C == 2)
{
    Console.WriteLine($"O numero {num} é primo");
}
else
{
    Console.WriteLine($"O numero {num} não é primo");
}