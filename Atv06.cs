using System;

int A, B, C;
int M = 0;

Console.WriteLine("Valor do primeiro numero");
A  = int.Parse(Console.ReadLine());

if (A > M)
{
    M = A;
}

Console.WriteLine("Valor do segundo numero");
B = int.Parse(Console.ReadLine());

if (B > M)
{
    M = B; 
}

Console.WriteLine("Valor do terceiro numero");
C = int.Parse(Console.ReadLine());

if (C > M)
{
    M = C; 
}

Console.WriteLine($"O maior numero é {M}");