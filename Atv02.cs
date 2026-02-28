using System;

int x1, x2, y1, y2;

Console.WriteLine("Digite o valor de x1");
x1 = int.Parse(Console.ReadLine());

Console.WriteLine("Digite o valor de x2");
x2 = int.Parse(Console.ReadLine());

Console.WriteLine("Digite o valor de y1");
y1 = int.Parse(Console.ReadLine());

Console.WriteLine("Digite o valor de y2");
y2 = int.Parse(Console.ReadLine());

double S01 = Math.Pow(x2 - x1, 2);
double S02 = Math.Pow(y2 - y1, 2);

double R =  Math.Sqrt(S01 + S02);

Console.WriteLine($"A distancia é {R}");