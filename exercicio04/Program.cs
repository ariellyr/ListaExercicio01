int numero1;
int numero2;
int numerox;

Console.WriteLine("Informe o primeiro numero: ");
numero1 = int.Parse(Console.ReadLine());

Console.WriteLine("Informe o segundo numero: ");
numero2 = int.Parse(Console.ReadLine());

numerox = numero1;
numero1 = numero2;
numero2 = numerox;

Console.WriteLine($"O valor permutado é: ");
Console.WriteLine($"O primeiro numero: {numero1}");
Console.WriteLine($"O segundo numero: {numero2}");