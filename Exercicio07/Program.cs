double carronovo;
double porcentagemdistribuidor;
double carro;
double porcentagemimposto;

Console.WriteLine("Informe o valor do carro: ");
carro = double.Parse(Console.ReadLine());

Console.WriteLine("Informe o valor do distribuidor: ");
porcentagemdistribuidor = double.Parse(Console.ReadLine());

porcentagemdistribuidor = 0.28;
porcentagemimposto = 0.45;

carronovo = carro + (carro * porcentagemdistribuidor) * (carro + porcentagemimposto);

Console.WriteLine($"O valor do carro novo é de: {carronovo}"); 