using System;

int i, N;
int P = 0;
int IP = 0;

for (i =  0; i < 10; i++)
{
    Console.WriteLine("Digite o numero");
    N = int.Parse(Console.ReadLine());
    
    if (N % 2 == 0)
    {
        P = P + 1;
    }
    else
    {
        IP = IP + 1;
    }
}

Console.WriteLine($"A quantidade de par foi {P}");
Console.WriteLine($"A quantidade de impar foi {IP}");