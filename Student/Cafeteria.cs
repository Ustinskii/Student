public class Cafeteria
{
    public string Name { get; set; }

    public Cafeteria(string name)
    {
        Name = name;
    }

    // Подписываемся на события студента с использованием лямбд
    public void SubscribeToStudentEvents(Student student)
    {
        student.OnLunch += message =>
        {
            Console.WriteLine($"[{Name}] Кормим {student.Name} обедом");
            Console.WriteLine("[Кафе] Приятного аппетита!\n");
        };

        student.OnCoffeeBreak += message =>
        {
            Console.WriteLine($"[{Name}] Поим {student.Name} кофе");
            Console.WriteLine("[Кафе] Наслаждайтесь кофе!\n");
        };
    }
}
