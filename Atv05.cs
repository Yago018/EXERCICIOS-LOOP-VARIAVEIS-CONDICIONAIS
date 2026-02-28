using System;

int num;

Console.WriteLine("Digite o numero");
num = int.Parse(Console.ReadLine());

if  (num % 2 == 0)
{
    Console.WriteLine($"O numero {num} é par");
}
else
{
    Console.WriteLine($"O numero {num} é impar");
}