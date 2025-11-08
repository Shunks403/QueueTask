using System.Text;

namespace QueueTask;

internal static class Task3
{
    public static void Run()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.WriteLine("=== Завдання 3: Кількість останніх викликів (RecentCounter) ===");

        RecentCounter recentCounter = new RecentCounter();

        Console.WriteLine("Вводьте значення t (мілісекунди). Порожній рядок — вихід у меню.");

        while (true)
        {
            Console.Write("t = ");
            string line = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(line))
                break;

            if (!int.TryParse(line, out int t))
            {
                Console.WriteLine("Некоректне число, спробуйте ще раз.");
                continue;
            }

            int res = recentCounter.Ping(t);
            Console.WriteLine($"Кількість запитів у діапазоні [{t - 3000}, {t}]: {res}");
        }
    }
}


public class RecentCounter
{
    private readonly Queue<int> queue;

    public RecentCounter()
    {
        queue = new Queue<int>();
    }

    public int Ping(int t)
    {
        
        queue.Enqueue(t);

        
        int minTime = t - 3000;
        while (queue.Count > 0 && queue.Peek() < minTime)
        {
            queue.Dequeue();
        }
        
        return queue.Count;
    }
}