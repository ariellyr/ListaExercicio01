using System.Net.NetworkInformation;

double ms;
double km;

Console.WriteLine("Informe um valor um valor em m/s: ");
ms = double.Parse(Console.ReadLine());

km = 3.6 * ms;

Console.WriteLine($"O valor em km {km}.");

