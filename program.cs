namespace Basics {
    internal class Program {
        static void Main(string[] args) {
            Console.WriteLine("Площу якої фігури ви хочете отримати?");
            Console.WriteLine("1 - Квадрат");
            Console.WriteLine("2 - Круг");
            Console.WriteLine("3 - Прямокутник");
            Console.WriteLine("4 - Трикутник");
            Console.Write("Ваш вибір: ");
            string choice = Console.ReadLine();
            switch (choice) {
                case "1": {
                        Console.Write("Введіть розмір сторони квадрата: ");
                        float side = float.Parse(Console.ReadLine());
                        float area = side * side;
                        Console.WriteLine($"Площа квадрата = {area}");
                        break;
                    }
                case "2": {
                        Console.Write("Введіть радіус круга: ");
                        float radius = float.Parse(Console.ReadLine());
                        float pi = 3.14f;
                        float area = pi * radius * radius;
                        Console.WriteLine($"Площа круга = {area}");
                        break;
                    }
                case "3": {
                        Console.Write("Введіть першу сторону прямокутника: ");
                        float sideA = float.Parse(Console.ReadLine());
                        Console.Write("Введіть другу сторону прямокутника: ");
                        float sideB = float.Parse(Console.ReadLine());
                        float area = sideA * sideB;
                        Console.WriteLine($"Площа прямокутника = {area}");
                        break;
                    }
                case "4": {
                        Console.Write("Введіть основу трикутника: ");
                        float baseLength = float.Parse(Console.ReadLine());
                        Console.Write("Введіть висоту трикутника: ");
                        float height = float.Parse(Console.ReadLine());
                        float area = (baseLength * height) / 2;
                        Console.WriteLine($"Площа трикутника = {area}");
                        break;
                    }
                default: {
                        Console.WriteLine("Невірний вибір фігури.");
                        break;
                    }
            }
        }
    }
}