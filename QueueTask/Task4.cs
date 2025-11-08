using System.Text;

namespace QueueTask;

internal static class Task4
    {
        public static void Run()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.WriteLine("=== Завдання 4: Дизайн замкнутої (циклічної) черги ===");

            Console.Write("Введіть розмір черги k: ");
            if (!int.TryParse(Console.ReadLine(), out int k) || k <= 0)
            {
                Console.WriteLine("Некоректний розмір.");
                return;
            }

            MyCircularQueue myQueue = new MyCircularQueue(k);

            while (true)
            {
                Console.WriteLine("\nМеню:");
                Console.WriteLine("1 — enQueue(value)");
                Console.WriteLine("2 — deQueue()");
                Console.WriteLine("3 — Front()");
                Console.WriteLine("4 — Rear()");
                Console.WriteLine("5 — isEmpty()");
                Console.WriteLine("6 — isFull()");
                Console.WriteLine("0 — Вихід у головне меню");
                Console.Write("Ваш вибір: ");

                string choice = Console.ReadLine();
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        Console.Write("Введіть value: ");
                        if (int.TryParse(Console.ReadLine(), out int value))
                        {
                            bool ok = myQueue.EnQueue(value);
                            Console.WriteLine(ok ? "enQueue: True" : "enQueue: False (черга заповнена)");
                        }
                        else
                        {
                            Console.WriteLine("Некоректне число.");
                        }
                        break;

                    case "2":
                        bool deq = myQueue.DeQueue();
                        Console.WriteLine($"deQueue: {deq}");
                        break;

                    case "3":
                        Console.WriteLine($"Front: {myQueue.Front()}");
                        break;

                    case "4":
                        Console.WriteLine($"Rear: {myQueue.Rear()}");
                        break;

                    case "5":
                        Console.WriteLine($"isEmpty: {myQueue.IsEmpty()}");
                        break;

                    case "6":
                        Console.WriteLine($"isFull: {myQueue.IsFull()}");
                        break;

                    case "0":
                        return;

                    default:
                        Console.WriteLine("Невірний вибір.");
                        break;
                }
            }
        }
    }

    public class MyCircularQueue
    {
        private readonly int[] data;
        private int head;
        private int count;
        private readonly int capacity;

        public MyCircularQueue(int k)
        {
            capacity = k;
            data = new int[capacity];
            head = 0;
            count = 0;
        }
        
        public bool EnQueue(int value)
        {
            if (IsFull())
                return false;

            int tailIndex = (head + count) % capacity;
            data[tailIndex] = value;
            count++;
            return true;
        }
        
        public bool DeQueue()
        {
            if (IsEmpty())
                return false;

            head = (head + 1) % capacity;
            count--;
            return true;
        }
        
        public int Front()
        {
            if (IsEmpty())
                return -1;

            return data[head];
        }
        
        public int Rear()
        {
            if (IsEmpty())
                return -1;

            int tailIndex = (head + count - 1 + capacity) % capacity;
            return data[tailIndex];
        }

        public bool IsEmpty()
        {
            return count == 0;
        }

        public bool IsFull()
        {
            return count == capacity;
        }
    }