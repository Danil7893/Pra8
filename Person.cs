using System;

public class Person
{
    public string Name;
    public int Age;

    public void PrintInfo()
    {
        Console.WriteLine($"Имя: {Name}, Возраст: {Age}");
    }
}