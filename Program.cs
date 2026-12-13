using System;

namespace Pra8
{
    class Program
    {
        static void Main(string[] args)
        {
            Person p = new Person();
            p.Name = "Иван";
            p.Age = 20;
            p.PrintInfo();

            Triangle t = new Triangle();
            t.ASide = 3;
            t.BSide = 4;
            t.CSide = 5;
            t.CalculateArea();
        }
    }
}