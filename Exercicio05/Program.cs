double salario;
double reajuste;
double aumento;
double novosalario;

Console.WriteLine("Informe o salario: ");
salario = double.Parse(Console.ReadLine());

Console.WriteLine("Informe o porcentual de reajuste: ");
reajuste = double.Parse(Console.ReadLine());

novosalario = (reajuste * salario) / 100;
reajuste = salario + reajuste;

Console.WriteLine($"O novo salario é igual a: {novosalario}."); 