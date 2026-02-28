using System;

int num;
int C = 0;
int S = 0;

while (C < 5)
{
    Console.WriteLine("Digite o Valor para soma");
    num = int.Parse(Console.ReadLine());

    S = S + num;
    C = C + 1;
}

Console.WriteLine($"O valor da soma é {S}");