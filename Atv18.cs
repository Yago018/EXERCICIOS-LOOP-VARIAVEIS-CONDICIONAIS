using System;

int i, num, M;
int S = 0;

for  (i = 1; i <= 5; i++)
{
    Console.WriteLine($"Digite a nota {i}");
    num = int.Parse( Console.ReadLine() );

    S = S + num;
}

M = S / 5;

Console.WriteLine($"A media das notas é {M}");