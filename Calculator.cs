namespace Calculadora_Switch;

public class Calculator(List<double> numbers, string signal)
{
    List<double> Numbers { get; set; } = numbers;
    public string Signal { get; set; } = signal;


    public double Calc(string signal)
    {
        double result = 0;
        switch (signal)
        {

            case "+":
                result = Numbers.Sum();
                break;

            case "-":
                result = Numbers[0];
                for (int i = 1; i < Numbers.Count; i++)
                {
                    result -= Numbers[i];
                }
                break;

            case "/":
                result = Numbers[0];
                for (int i = 1; i < Numbers.Count; i++)
                {
                    result /= Numbers[i];
                }
                break;

            case "*":
                result = 1;
                foreach (double n in Numbers)
                {
                    result *= n;
                }
                break;
        }
        return result;
    }
}
