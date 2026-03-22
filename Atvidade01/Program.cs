using System;

public static class ConversorTemperatura
{
    public static double CelsiusParaFahrenheit(double c)
    {
        return (c * 9 / 5) + 32;
    }

    public static double FahrenheitParaCelsius(double f)
    {
        return (f - 32) * 5 / 9;
    }
}

class Program
{
    static void Main(string[] args)
    {
        Console.Write("Digite a temperatura em Celsius: ");
        double c = double.Parse(Console.ReadLine());

        double f = ConversorTemperatura.CelsiusParaFahrenheit(c);
        Console.WriteLine("Em Fahrenheit: " + f);

        Console.Write("Digite a temperatura em Fahrenheit: ");
        double f2 = double.Parse(Console.ReadLine());

        double c2 = ConversorTemperatura.FahrenheitParaCelsius(f2);
        Console.WriteLine("Em Celsius: " + c2);
    }
}