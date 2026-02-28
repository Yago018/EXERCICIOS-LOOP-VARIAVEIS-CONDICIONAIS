using System;

int A, B, C;

Console.WriteLine("Digite o primeiro valor");
A = int.Parse(Console.ReadLine());

Console.WriteLine("Digite o segundo valor");
B = int.Parse(Console.ReadLine());

Console.WriteLine("Digite o terceiro valor");
C = int.Parse(Console.ReadLine());

if (A < 0 || B < 0 ||  C < 0)
{
    Console.WriteLine("Erro");
}
else
{
    int S = A + B + C;
    Console.WriteLine($"O valor da soma é {S}");
}