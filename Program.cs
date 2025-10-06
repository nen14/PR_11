//***************************************
//* Практическая работа №11             *
//* Выполнил: Щур А.В.,группа 2-ИСПД    *
//* Задание:Практическая работа 11      *
//***************************************

using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace PR_11
{
    internal class Program
    {
        static void Main(string[] args)
        {
            {
                Console.Title = "PR_10";
                Console.Clear();
                Console.WriteLine("Здравствуйте!");
                string s1;
                Console.WriteLine("Введите слово: ");
                s1 = Console.ReadLine();
                string input = s1;
                var result = new String(input.Distinct().ToArray());
                Console.WriteLine(result);
                string work;
                do
                {
                    Console.Write("+/-: ");
                    work = Convert.ToString(Console.ReadLine());
                    if (work != "+" && work != "-")
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Повторите ввод!");
                        Console.ResetColor();
                    }
                }
                while (work != "+" && work != "-");
                if (work == "-") break;
            }
            while (true) break;
                Console.ReadKey();
        }
    }
}