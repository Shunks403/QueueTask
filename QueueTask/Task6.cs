using System.Text;

namespace QueueTask;

internal static class Task6
{
    public static void Run()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.WriteLine("=== Завдання 6: Максимум ковзаючого вікна ===");
        Console.WriteLine("Введіть масив цілих чисел через пробіл (наприклад: 1 3 -1 -3 5 3 6 7):");

        string line = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(line))
        {
            Console.WriteLine("Порожній ввід.");
            return;
        }

        string[] parts = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        int[] nums = Array.ConvertAll(parts, int.Parse);

        Console.Write("Введіть k (розмір вікна): ");
        if (!int.TryParse(Console.ReadLine(), out int k) || k <= 0 || k > nums.Length)
        {
            Console.WriteLine("Некоректне k.");
            return;
        }

        int[] result = MaxSlidingWindow(nums, k);

        Console.WriteLine("Максимуми для кожного вікна:");
        Console.WriteLine("[ " + string.Join(", ", result) + " ]");
    }

    public static int[] MaxSlidingWindow(int[] nums, int k)
    {
        int n = nums.Length;
        if (n == 0 || k == 0)
            return Array.Empty<int>();

        int[] result = new int[n - k + 1];


        LinkedList<int> deque = new LinkedList<int>();

        for (int i = 0; i < n; i++)
        {

            if (deque.Count > 0 && deque.First.Value <= i - k)
            {
                deque.RemoveFirst();
            }

            while (deque.Count > 0 && nums[deque.Last.Value] <= nums[i])
            {
                deque.RemoveLast();
            }


            deque.AddLast(i);

            if (i >= k - 1)
            {
                result[i - (k - 1)] = nums[deque.First.Value];
            }
        }

        return result;
    }
}