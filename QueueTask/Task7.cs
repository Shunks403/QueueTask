using System.Text;

namespace QueueTask;

 internal static class Task7
    {
        public static void Run()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.WriteLine("=== Завдання 7: Обмежена сума підпослідовності ===");
            Console.WriteLine("Введіть масив цілих чисел через пробіл (наприклад: 10 2 -10 5 20):");

            string line = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(line))
            {
                Console.WriteLine("Порожній ввід.");
                return;
            }

            string[] parts = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            int[] nums = Array.ConvertAll(parts, int.Parse);

            Console.Write("Введіть k: ");
            if (!int.TryParse(Console.ReadLine(), out int k) || k <= 0 || k > nums.Length)
            {
                Console.WriteLine("Некоректне k.");
                return;
            }

            int result = ConstrainedSubsequenceSum(nums, k);
            Console.WriteLine($"Максимальна сума підпослідовності: {result}");
        }

      
        public static int ConstrainedSubsequenceSum(int[] nums, int k)
        {
            int n = nums.Length;
            int[] dp = new int[n];

           
            LinkedList<int> deque = new LinkedList<int>();

            int answer = int.MinValue;

            for (int i = 0; i < n; i++)
            {
                
                while (deque.Count > 0 && deque.First.Value < i - k)
                {
                    deque.RemoveFirst();
                }

              
                int best = deque.Count > 0 ? dp[deque.First.Value] : 0;

                
                dp[i] = nums[i] + Math.Max(0, best);

                
                if (dp[i] > answer)
                    answer = dp[i];

               
                while (deque.Count > 0 && dp[deque.Last.Value] <= dp[i])
                {
                    deque.RemoveLast();
                }
                
                deque.AddLast(i);
            }

            return answer;
        }
    }