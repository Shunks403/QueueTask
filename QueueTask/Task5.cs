using System.Text;

namespace QueueTask;

internal static class Task5
    {
        public static void Run()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.WriteLine("=== Завдання 5: Штампування послідовності ===");
            
            Console.Write("Введіть stamp: ");
            string stamp = Console.ReadLine();
            
            Console.Write("Введіть target: ");
            string target = Console.ReadLine();

            int[] result = MovesToStamp(stamp, target);

            Console.WriteLine("Результат (індекси штампування зліва направо):");
            if (result.Length == 0)
            {
                Console.WriteLine("[ ]");
            }
            else
            {
                Console.WriteLine("[ " + string.Join(", ", result) + " ]");
            }
        }

        
        public static int[] MovesToStamp(string stamp, string target)
        {
            int n = target.Length;
            int m = stamp.Length;
            char[] S = stamp.ToCharArray();
            char[] T = target.ToCharArray();

            bool[] visited = new bool[n - m + 1]; 
            int replaced = 0;                     
            List<int> res = new List<int>();

            bool changed = true;

            while (replaced < n && changed)
            {
                changed = false;

                for (int i = 0; i <= n - m; i++)
                {
                    if (!visited[i] && CanStamp(S, T, i))
                    {
                        int replacedNow = DoStamp(T, i, m);
                        if (replacedNow > 0)
                        {
                            visited[i] = true;
                            changed = true;
                            replaced += replacedNow;
                            res.Add(i);
                            if (replaced == n)
                                break;
                        }
                        else
                        {
                            visited[i] = true; 
                        }
                    }
                }
            }

            if (replaced < n)
                return Array.Empty<int>();

           
            res.Reverse();
            return res.ToArray();
        }

        
        private static bool CanStamp(char[] stamp, char[] target, int pos)
        {
            bool hasNonQuestion = false;
            for (int i = 0; i < stamp.Length; i++)
            {
                char tc = target[pos + i];
                char sc = stamp[i];

                if (tc == '?') 
                    continue;

                if (tc != sc)
                    return false;

                hasNonQuestion = true;
            }

            return hasNonQuestion; 
        }

        
        private static int DoStamp(char[] target, int pos, int m)
        {
            int changed = 0;
            for (int i = 0; i < m; i++)
            {
                if (target[pos + i] != '?')
                {
                    target[pos + i] = '?';
                    changed++;
                }
            }
            return changed;
        }
    }