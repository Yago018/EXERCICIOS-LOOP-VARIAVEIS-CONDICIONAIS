using System;

int A, B, S;
string O;

Console.WriteLine("Digite o valor de A");
A = int.Parse(Console.ReadLine());

Console.WriteLine("Qual a operação (+, -, *, /)");
O = Console.ReadLine();

Console.WriteLine("Digite o valor de B");
B = int.Parse(Console.ReadLine());

if  (O == "+")
{
    S = A + B;
    Console.WriteLine($"O resultado da soma dos dois volores é {S}");
}

if (O == "-")
{
    S = A - B;
    Console.WriteLine($"O resultado da subtração dos dois volores é {S}");
}

if (O == "*")
{
    S = A * B;
    Console.WriteLine($"O resultado da multiplicação dos dois volores é {S}");
}

if (O == "/")
{
    S = A / B;
    Console.WriteLine($"O resultado da divisão dos dois volores é {S}");
}