using System.Text;
using QueueTask;

internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== Тема: Черги (Queue) ===\n");
                Console.WriteLine("Виберіть завдання:");
                Console.WriteLine("1 — Перший унікальний символ у рядку");
                Console.WriteLine("2 — Реалізація стека за допомогою черг");
                Console.WriteLine("3 — Кількість останніх викликів (RecentCounter)");
                Console.WriteLine("4 — Дизайн замкнутої черги (MyCircularQueue)");
                Console.WriteLine("5 — Штампування послідовності");
                Console.WriteLine("6 — Максимум ковзаючого вікна");
                Console.WriteLine("7 — Обмежена сума підпослідовності");
                Console.WriteLine("0 — Вихід з програми");
                Console.Write("\nВаш вибір: ");

                string choice = Console.ReadLine();
                Console.Clear();

                switch (choice)
                {
                    case "1":
                        Task1.Run();
                        break;
                    case "2":
                        Task2.Run();
                        break;
                    case "3":
                        Task3.Run();
                        break;
                    case "4":
                        Task4.Run();
                        break;
                    case "5":
                        Task5.Run();
                        break;
                    case "6":
                        Task6.Run();
                        break;
                    case "7":
                        Task7.Run();
                        break;
                    case "0":
                        Console.WriteLine("Вихід з програми...");
                        return;
                    default:
                        Console.WriteLine("Невірний вибір. Спробуйте ще раз.");
                        break;
                }

                Console.WriteLine("\nНатисніть будь-яку клавішу, щоб повернутись у меню...");
                Console.ReadKey();
            }
        }
    }