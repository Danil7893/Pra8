using System;

public class Triangle
{
    public double ASide, BSide, CSide;

    public double CalculateArea()
    {
        double p = (ASide + BSide + CSide) / 2;
        double area = Math.Sqrt(p * (p - ASide) * (p - BSide) * (p - CSide));
        Console.WriteLine($"Площадь: {area}");
        return area;
    }
}