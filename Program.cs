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
        }
    }
}