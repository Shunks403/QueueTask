using System.Text;

namespace QueueTask;

internal static class Task2
    {
        public static void Run()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.WriteLine("=== Завдання 2: Реалізація стека за допомогою черг ===");

            MyStack stack = new MyStack();

            while (true)
            {
                Console.WriteLine("\nМеню:");
                Console.WriteLine("1 — push (додати елемент)");
                Console.WriteLine("2 — pop (видалити верхній елемент)");
                Console.WriteLine("3 — top (показати верхній елемент)");
                Console.WriteLine("4 — empty (перевірити, чи стек порожній)");
                Console.WriteLine("0 — вихід у головне меню");
                Console.Write("Ваш вибір: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Console.Write("Введіть число: ");
                        if (int.TryParse(Console.ReadLine(), out int x))
                        {
                            stack.Push(x);
                            Console.WriteLine($"Додано: {x}");
                        }
                        else
                            Console.WriteLine("Некоректне число!");
                        break;

                    case "2":
                        try
                        {
                            Console.WriteLine($"Видалено: {stack.Pop()}");
                        }
                        catch
                        {
                            Console.WriteLine("Стек порожній!");
                        }
                        break;

                    case "3":
                        try
                        {
                            Console.WriteLine($"Верхній елемент: {stack.Top()}");
                        }
                        catch
                        {
                            Console.WriteLine("Стек порожній!");
                        }
                        break;

                    case "4":
                        Console.WriteLine(stack.Empty() ? "Стек порожній." : "Стек містить елементи.");
                        break;

                    case "0":
                        return;

                    default:
                        Console.WriteLine("Невірний вибір!");
                        break;
                }
            }
        }
    }

    
    public class MyStack
    {
        private Queue<int> q1 = new Queue<int>();
        private Queue<int> q2 = new Queue<int>();

        public void Push(int x)
        {
            q2.Enqueue(x);

            
            while (q1.Count > 0)
            {
                q2.Enqueue(q1.Dequeue());
            }
            
            (q1, q2) = (q2, q1);
        }

        public int Pop()
        {
            if (Empty())
                throw new InvalidOperationException("Стек порожній!");

            return q1.Dequeue();
        }

        public int Top()
        {
            if (Empty())
                throw new InvalidOperationException("Стек порожній!");

            return q1.Peek();
        }

        public bool Empty()
        {
            return q1.Count == 0;
        }
    }