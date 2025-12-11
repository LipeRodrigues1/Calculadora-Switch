
using System.Globalization;
using Calculadora_Switch;

Console.WriteLine("Digite a operação: ");
string op = Console.ReadLine();

List<double> n = [];

while (true)
{
    System.Console.Write("Digite o número: ");
    string entrada = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(entrada))
        break;

    if (double.TryParse(entrada, NumberStyles.Any, CultureInfo.InvariantCulture, out double valor))
    {
        n.Add(valor);
    }
    else
    {
        Console.WriteLine("Valor inválido, tente novamente.");
    }
}

Calculator calc = new(n,op);
System.Console.WriteLine("Resultado: " + calc.Calc(op));
