double minhasombra;
double alturasobra;
double sombrapredio;
double alturapredio;

Console.WriteLine("Informe sua altura: ");
minhasombra = double.Parse(Console.ReadLine());

Console.WriteLine("Informe o valor da sombra do prédio: ");
sombrapredio = double.Parse(Console.ReadLine());

Console.WriteLine("Informe sua altura: ");
alturasobra = double.Parse(Console.ReadLine());

alturapredio = (alturasobra * alturapredio) / minhasombra;

Console.WriteLine($"A altura do predio é {alturapredio}.");

