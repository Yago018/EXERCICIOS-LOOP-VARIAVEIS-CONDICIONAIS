using System;

int i, num;
int R = 1;

Console.WriteLine("Digite o valor");
num = int.Parse(Console.ReadLine());

for (i = num; i > 1; i--)
{
    R = R * i;
}

Console.WriteLine(R);