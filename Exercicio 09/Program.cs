double distancia;
double velocidade;
double litros;
double tempo;

Console.WriteLine("Informe a distancia: ");
distancia = double.Parse(Console.ReadLine()); 

Console.WriteLine("Informe a velocidade: ");
velocidade = double.Parse(Console.ReadLine());

tempo = distancia / velocidade;
litros = distancia / 12;

Console.WriteLine($"A quantidade de litros de combustivel: {litros}, e o tempo: {tempo}.");