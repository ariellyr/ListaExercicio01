int numero;
int sucessor;
int antecessor;

Console.WriteLine("Informe um número: ");
numero = int.Parse(Console.ReadLine());

antecessor = numero - 1;
sucessor = numero + 1;

Console.WriteLine($"O antecessor do número: {numero} é igual a {antecessor}, e o sucessor é {sucessor}.");

