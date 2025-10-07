double salariofixo;
double qtdcarro;
double comissao;
double salariofinal;

Console.WriteLine("Informe a quantidade de carros vendidos: ");
qtdcarro = double.Parse(Console.ReadLine());

salariofixo = 1500;
comissao = 0.05;

salariofinal = salariofixo + (qtdcarro * comissao);

Console.WriteLine($"O salario fixo é de {salariofixo}");
Console.WriteLine($"A quantidade de carros vendidos é de {qtdcarro}");
Console.WriteLine($"O salario final é {salariofinal}");