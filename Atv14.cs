using System;

int num, i;

Console.WriteLine("Digite o numero");
num = int.Parse(Console.ReadLine());

for  (i = 0; i <= num; i++)
{
    if (i % 2 == 0)
    {
        Console.WriteLine(i);
    }
}