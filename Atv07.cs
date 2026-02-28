using System;

int A, B;
int M = 0;

Console.WriteLine("Digite o valor do primeiro numero");
A = int.Parse(Console.ReadLine());

Console.WriteLine("Digite o valor do segundo numero");
B = int.Parse(Console.ReadLine());

if (A == B)
{
    Console.WriteLine("Numeros iguais");
}

if (A > M)
{
    M = A;
}

if (B > M)
{
    M = B; 
}

Console.WriteLine($"O maior numero é {M}");