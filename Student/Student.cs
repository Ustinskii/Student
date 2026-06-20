using System;

public class Student
{
    public string Name { get; set; }

    // События с инициализацией через лямбда-выражения
    public event Action<string> OnLunch = message => Console.WriteLine(message);
    public event Action<string> OnCoffeeBreak = message => Console.WriteLine(message);

    public Student(string name)
    {
        Name = name;
    }

    // Метод посещения пар с использованием лямбда-выражений
    public void AttendClasses(int numberOfClasses)
    {
        Console.WriteLine($"\n{Name} начинает учебный день с {numberOfClasses} парами:");

        for (int i = 1; i <= numberOfClasses; i++)
        {
            Console.WriteLine($"Пара {i} — посещение");

            // Проверка на обед после 2-й пары
            if (i == 2)
                OnLunch?.Invoke($"{Name} испытывает голод — время обеда!");

            // Проверка на кофе-брейк после 4-й пары
            else if (i == 4)
                OnCoffeeBreak?.Invoke($"{Name} устал — время кофе-тайма!");
        }

        Console.WriteLine($"{Name} закончил учебный день\n");
    }
}
