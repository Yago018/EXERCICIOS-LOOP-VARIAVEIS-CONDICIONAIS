using System;

double A, B;

Console.WriteLine("Valor do Primeiro");
A = int.Parse(Console.ReadLine());

Console.WriteLine("Valor do Segundo");
B = int.Parse(Console.ReadLine());

double S = A +  B;
double M = A * B;
double D = A / B;

Console.WriteLine($"A some é {S}");

Console.WriteLine($"A Multiplicação é {M}");

Console.WriteLine($"A Divisão é {D}");