using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp12
{
    class Task1
    {
        public static void Run()
        {
            Console.WriteLine("Задание 1: ");
            Queue<string> customers = new Queue<string>();
            customers.Enqueue("Анна");
            customers.Enqueue("Анастасия");
            customers.Enqueue("Александр");
            customers.Enqueue("Михаил");
            customers.Enqueue("Иван");

            Console.WriteLine("Очередь: ");
            bool first = true;
            foreach (string customer in customers)
            {
                if (!first)
                    Console.WriteLine(customer);
                first = false;
            }
            Console.WriteLine();

            while (customers.Count > 0)
            {
                Console.WriteLine($"Обслуживаем: {customers.Dequeue()}");
            }
            Console.WriteLine("Очередь пуста!\n");
        }
    }
    class Task2
    {
        public static void Run()
        {
            Console.WriteLine("Задание 2: ");
            Console.WriteLine("Введите строки (пустая строка - конец): ");
            Stack<string> actions = new Stack<string>();
            while (true)
            {
                string input = Console.ReadLine();
                if (string.IsNullOrEmpty(input))
                    break;
                actions.Push(input);
            }

            Console.WriteLine("Вывод: ");
            while (actions.Count > 0)
            {
                Console.WriteLine(actions.Pop());
            }
            Console.WriteLine();
        }
    }
    class Task3
    {
        public static void Run()
        {
            Console.WriteLine("Задание 3: ");
            Console.WriteLine("Введите имена (пустая строка - конец): ");
            HashSet<string> unqNames = new HashSet<string>();

            while (true)
            {
                string name = Console.ReadLine();
                if (string.IsNullOrEmpty(name))
                    break;
                unqNames.Add(name);
            }
            List<string> sortedNames = new List<string>(unqNames);
            sortedNames.Sort();

            Console.WriteLine("Уникальные: ");
            bool first = true;
            foreach (string name in sortedNames)
            {
                if (!first)
                {
                    Console.WriteLine(name);
                }
                first = false;
            }
            Console.WriteLine("\n");
        }
    }

    class Task4
    {
        public static void Run()
        {
            Console.WriteLine("Задание 4: ");
            LinkedList<string> history = new LinkedList<string>();
            LinkedListNode<string> currentNode = null;
            history.AddLast("google.com");
            history.AddLast("youtube.com");
            history.AddLast("github.com");
            currentNode = history.Last;

            Console.WriteLine("Начальная история браузера:");
            bool first = true;
            foreach (string page in history)
            {
                if (!first)
                    Console.Write(" → ");
                Console.Write(page);
                first = false;
            }
            Console.WriteLine();
            Console.WriteLine($"Текущая страница: {currentNode.Value}");
            Console.WriteLine("\nКоманда: back");
            if (currentNode.Previous != null)
            {
                currentNode = currentNode.Previous;
                Console.WriteLine($"Текущая страница: {currentNode.Value}");
            }

            Console.WriteLine("\nКоманда: back");
            if (currentNode.Previous != null)
            {
                currentNode = currentNode.Previous;
                Console.WriteLine($"Текущая страница: {currentNode.Value}");
            }
            Console.WriteLine();
        }
    }

    class Task5
    {
        public static void Run()
        {
            Console.WriteLine("Задание 5: Простой кэш на 3 элемента");

            Dictionary<string, bool> cache = new Dictionary<string, bool>();
            Queue<string> order = new Queue<string>();

            void AddToCache(string url)
            {
                Console.WriteLine($"\nДобавляем: {url}");

                if (!cache.ContainsKey(url))
                {
                    if (cache.Count >= 3)
                    {
                        string oldest = order.Dequeue();
                        cache.Remove(oldest);
                        Console.WriteLine($"Удаляем самую старую: {oldest}");
                    }

                    cache[url] = true;
                    order.Enqueue(url);
                }

                Console.Write("Текущий кэш: ");
                bool first = true;
                foreach (string item in order)
                {
                    if (!first)
                        Console.Write(", ");
                    Console.Write(item);
                    first = false;
                }
                Console.WriteLine();
            }

            AddToCache("google.com");
            AddToCache("youtube.com");
            AddToCache("github.com");
            AddToCache("vk.com");

            Console.WriteLine();
        }
    }


    class Program
    {
        static void Main(string[] args)
        {
            Task1.Run();
            Task2.Run();
            Task3.Run();
            Task4.Run();
            Task5.Run();

            Console.ReadLine();
        }
    }
}