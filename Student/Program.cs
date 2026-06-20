class Program
{
    static void Main()
    {
        // Создаём студента и кафе
        var student = new Student("Иван Петров");
        var cafeteria = new Cafeteria("Студенческое кафе №1");

        // Подписываем кафе на события студента
        cafeteria.SubscribeToStudentEvents(student);

        // Генерируем случайное количество пар (2–5)
        var random = new Random();
        int numberOfClasses = random.Next(2, 6); // 2–5 пар

        // Студент посещает пары
        student.AttendClasses(numberOfClasses);

        Console.ReadKey(); // Ожидание нажатия клавиши перед закрытием
    }
}

