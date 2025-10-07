int totaleleitores;
int votosbrancos;
int votosnulos;
int votosvalidos;
int percentualvotosbrancos;
int percentualvotosvalidos;
int percentualvotosnulos;

Console.WriteLine("Informe a quantidade de votos brancos: ");
votosbrancos = int.Parse(Console.ReadLine());

Console.WriteLine("Informe a quantidade de votos nulos: ");
votosnulos = int.Parse(Console.ReadLine());

Console.WriteLine("Informe a quantidade de votos validos: ");
votosvalidos = int.Parse(Console.ReadLine());

totaleleitores = votosbrancos + votosnulos + votosvalidos;

percentualvotosbrancos = (totaleleitores / votosbrancos) * 100;
percentualvotosnulos = (totaleleitores / votosvalidos) * 100;
percentualvotosvalidos = (totaleleitores / votosvalidos) * 100;


Console.WriteLine($"O total de votos brancos {votosbrancos}, seu percentual: {percentualvotosbrancos}");
Console.WriteLine($"O total de eleitores: {totaleleitores}");
Console.WriteLine($"A quantia de votos nulos {votosnulos}, seu percentual: {percentualvotosvalidos}");
Console.WriteLine($"A quantia de votos validos {votosvalidos}, seu percentual: {percentualvotosvalidos}"); 


