using System.Text;

namespace QueueTask;

internal static class Task1
{
    public static void Run()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.WriteLine("=== Завдання 1: Перший унікальний символ у рядку ===");
        Console.WriteLine("Введіть рядок:");
        string s = Console.ReadLine();

        int index = FirstUniqChar(s);
        Console.WriteLine($"Результат: {index}");
    }

    public static int FirstUniqChar(string s)
    {
        if (string.IsNullOrEmpty(s))
            return -1;

        Dictionary<char, int> frequency = new Dictionary<char, int>();

       
        foreach (char c in s)
        {
            if (frequency.ContainsKey(c))
                frequency[c]++;
            else
                frequency[c] = 1;
        }

        
        for (int i = 0; i < s.Length; i++)
        {
            if (frequency[s[i]] == 1)
                return i;
        }

        return -1;
    }
}