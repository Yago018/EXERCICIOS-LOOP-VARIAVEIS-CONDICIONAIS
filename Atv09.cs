using System;

int C = 0;
int S = 0;

while (C <= 100)
{
    S = S + C;
    C = C + 1;
}

Console.WriteLine($"O valor de {S}");