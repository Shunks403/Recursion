using System;


    
    public class ListNode
    {
        public int val;
        public ListNode next;

        public ListNode(int val = 0, ListNode next = null)
        {
            this.val = val;
            this.next = next;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;
            
            Console.WriteLine("=== ЗАВДАННЯ 1: Розвернути строку ===");
            Console.Write("Введіть строку: ");
            string input1 = Console.ReadLine();
            Console.Write("Результат: ");
            PrintReversed(input1);
            Console.WriteLine();

            Console.WriteLine("=== ЗАВДАННЯ 2: Поміняти місцями кожні два сусідні вузли ===");
            Console.Write("Введіть елементи списку через пробіл: ");
            string[] parts = Console.ReadLine().Split(' ', StringSplitOptions.RemoveEmptyEntries);
            int[] nums = Array.ConvertAll(parts, int.Parse);
            ListNode list = BuildList(nums);
            Console.Write("Вихідний список: ");
            PrintList(list);
            ListNode swapped = SwapPairs(list);
            Console.Write("Після перестановки: ");
            PrintList(swapped);
            Console.WriteLine();

            Console.WriteLine("=== ЗАВДАННЯ 3: Числа Фібоначчі ===");
            Console.Write("Введіть n: ");
            int nFib = int.Parse(Console.ReadLine());
            Console.WriteLine($"F({nFib}) = {Fib(nFib)}");
            Console.WriteLine();

            Console.WriteLine("=== ЗАВДАННЯ 4: Сходи ===");
            Console.Write("Введіть n (кількість сходинок): ");
            int nStairs = int.Parse(Console.ReadLine());
            Console.WriteLine($"Кількість способів піднятися: {ClimbStairs(nStairs)}");
            Console.WriteLine();

            Console.WriteLine("=== ЗАВДАННЯ 5: Піднесення до степеня ===");
            Console.Write("Введіть x: ");
            double x = double.Parse(Console.ReadLine());
            Console.Write("Введіть n (ступінь): ");
            int nPow = int.Parse(Console.ReadLine());
            Console.WriteLine($"Результат: {MyPow(x, nPow)}");
        }

      
        public static void PrintReversed(string s)
        {
            if (s == null)
            {
                Console.WriteLine();
                return;
            }

            for (int i = s.Length - 1; i >= 0; i--)
            {
                Console.Write(s[i]);
            }
            Console.WriteLine();
        }

      
        public static ListNode SwapPairs(ListNode head)
        {
            ListNode dummy = new ListNode(0, head);
            ListNode prev = dummy;

            while (prev.next != null && prev.next.next != null)
            {
                ListNode first = prev.next;
                ListNode second = prev.next.next;

                
                first.next = second.next;
                second.next = first;
                prev.next = second;

                prev = first; 
            }

            return dummy.next;
        }

        public static ListNode BuildList(int[] values)
        {
            ListNode dummy = new ListNode();
            ListNode current = dummy;
            foreach (int v in values)
            {
                current.next = new ListNode(v);
                current = current.next;
            }
            return dummy.next;
        }

        public static void PrintList(ListNode head)
        {
            ListNode current = head;
            while (current != null)
            {
                Console.Write(current.val);
                if (current.next != null) Console.Write(" -> ");
                current = current.next;
            }
            Console.WriteLine();
        }

      
        public static int Fib(int n)
        {
            if (n == 0) return 0;
            if (n == 1) return 1;

            int prev2 = 0;
            int prev1 = 1;

            for (int i = 2; i <= n; i++)
            {
                int current = prev1 + prev2;
                prev2 = prev1;
                prev1 = current;
            }

            return prev1;
        }

        
        public static int ClimbStairs(int n)
        {
            if (n <= 2) return n;

            int prev2 = 1;
            int prev1 = 2;

            for (int i = 3; i <= n; i++)
            {
                int current = prev1 + prev2;
                prev2 = prev1;
                prev1 = current;
            }

            return prev1;
        }

       
        public static double MyPow(double x, int n)
        {
            if (n == 0) return 1.0;

            long exp = n;
            if (exp < 0)
            {
                x = 1 / x;
                exp = -exp;
            }

            double result = 1.0;
            double current = x;

            while (exp > 0)
            {
                if ((exp & 1) == 1)
                {
                    result *= current;
                }

                current *= current;
                exp >>= 1;
            }

            return result;
        }
    }

