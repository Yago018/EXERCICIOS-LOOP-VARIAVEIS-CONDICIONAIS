using System;

int num, i, tab;

Console.WriteLine("Qual o valor:");
num = int.Parse(Console.ReadLine());

for (i = 1; i <= 10; i++)
{
    tab = num * i;
    
    Console.WriteLine($"{num} X {i} = {tab}");
}