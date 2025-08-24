using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace Homework_1
{
    internal class Program
    {
        static void WriteToFile(string path, string content)
        {
            StreamWriter sw = new StreamWriter(path, true);
            sw.Write(content);
            sw.Close();
        }
        static void WriteToFile1(string path, string content)
        {
            StreamWriter sw1 = new StreamWriter(path, true);
            sw1.Write(content);
            sw1.Close();
        }

        static void Main(string[] args)
        {
            // Таблица умножения
            if (args.Length != 2)
            {
                Console.WriteLine("Необходимо указать два числа");
                return;
            }

            try
            {
                int n = int.Parse(args[0]);
                int m = int.Parse(args[1]);
                string result = "";

                for (int i = 1; i <= n; i++)
                {
                    for (int j = 1; j <= m; j++)
                    {
                        result += $"{i * j}\t";
                    }
                    result += "\n";
                }
                Console.WriteLine(result);
                WriteToFile("out.txt", result);
                Console.WriteLine("Таблица умножения сохранена в out.txt");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Ошибка!");
            }

            string result1 = string.Empty;
            Console.WriteLine("Введите число:");
            int a = int.Parse(Console.ReadLine());

            for (int num = 2; num <= a; num++)
            {
                bool prost = true;

                for (int i = 2; i <= num / 2; i++)
                {
                    if (num % i == 0)
                    {
                        prost = false;
                        break;
                    }
                }

                if (prost)
                {
                    result1 += $"{num}\t";
                }
            }

            Console.WriteLine("Простые числа до " + a + ":");
            Console.WriteLine(result1);

            WriteToFile1("out1.txt", result1);
            Console.WriteLine("Простые числа сохранены в out1.txt");

            Console.ReadKey();
        }
    }
}