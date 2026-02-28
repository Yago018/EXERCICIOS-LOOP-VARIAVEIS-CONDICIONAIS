double num, M1, M2;

Console.WriteLine("Digite o valor");
num = double.Parse(Console.ReadLine());

M1 = num * 2;
M2 = num * 3;

double R = Math.Sqrt(num);

Console.WriteLine($"O dobro de {num} é {M1}");
Console.WriteLine($"O triplo de {num} é {M2}");
Console.WriteLine($"A raiz de {num} é {R}");