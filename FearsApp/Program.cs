using System.Collections.Specialized;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.Metrics;
using System.Dynamic;
using System.Globalization;
using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using System.Runtime.Serialization.Formatters;
using System.Security.Cryptography.X509Certificates;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace FirstApp
{
    class Program
    {
        static void Main(string[] args)
        {
            bool isZeroNow;
            string[,] map = new string[3, 3]
            {
                 {"1", "2", "3"},
                 {"4", "5", "6"},
                 {"7", "8", "9"}
            };
            for (int i = 1; i < 10; i++)
            {
                if (i % 2 == 0)
                {
                    Console.WriteLine("Ходят нолики");
                    isZeroNow = true;
                }
                else
                {
                    Console.WriteLine("Ходят крестики");
                    isZeroNow = false;
                }

                PrintMap(map);

                Console.WriteLine("Введите цифру вашего хода:");
                Console.WriteLine();
                string cellNumber = GetPlayerCellNumber(map);
                MakeMove(map, cellNumber, isZeroNow);
                Console.WriteLine();

                bool isSuccess = HasWinner(map);

                if (isSuccess)
                {
                    PrintMap(map);
                    if (isZeroNow)
                    {
                        Console.WriteLine();
                        Console.WriteLine("Нолики победили!");
                    }
                    else
                    {
                        Console.WriteLine();
                        Console.WriteLine("Крестики победили!");
                    }
                    bool a = NewGame();
                    map = NewMap(a, map);
                    i = Ii(a, i);
                    
                }
                else if (i == 9 && isSuccess == false)
                {
                    PrintMap(map);
                    Console.WriteLine();
                    Console.WriteLine("Ничья!");
                    bool a = NewGame();
                    map = NewMap(a, map);
                    i = Ii(a, i);
                }
                else
                {
                    continue;
                }
            }

        }
        static void PrintMap(string[,] map)
        {
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    if (map[i, j] == "X")
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.Write(map[i, j] + " ");
                        Console.ResetColor();
                        continue;
                    }
                    if (map[i, j] == "O")
                    {
                        Console.ForegroundColor = ConsoleColor.Blue;
                        Console.Write(map[i, j] + " ");
                        Console.ResetColor();
                        continue;
                    }
                    Console.Write(map[i, j] + " ");
                }
                Console.WriteLine();
            }
        }
        static bool IsMoveCorrect(string[,] map, string input)
        {
            switch (input)
            {
                case "1":
                    if (input == map[0, 0]) { return true; }
                    else { return false; }
                    break;
                case "2":
                    if (input == map[0, 1]) { return true; }
                    else { return false; }
                    break;
                case "3":
                    if (input == map[0, 2]) { return true; }
                    else { return false; }
                    break;
                case "4":
                    if (input == map[1, 0]) { return true; }
                    else { return false; }
                    break;
                case "5":
                    if (input == map[1, 1]) { return true; }
                    else { return false; }
                    break;
                case "6":
                    if (input == map[1, 2]) { return true; }
                    else { return false; }
                    break;
                case "7":
                    if (input == map[2, 0]) { return true; }
                    else { return false; }
                    break;
                case "8":
                    if (input == map[2, 1]) { return true; }
                    else { return false; }
                    break;
                case "9":
                    if (input == map[2, 2]) { return true; }
                    else { return false; }
                    break;
                default: return false;
            }
        }
        static string GetPlayerCellNumber(string[,] map)
        {
            int b;
            bool n = false;
            bool y = false;
            string a = "";
            bool x = false;
            a = Console.ReadLine();
            while (n == false || y == false || x == false)
            {

                x = int.TryParse(a, out b);
                if (x == false)
                {
                    Console.WriteLine("Неверный ввод. Пожалуйста, введите цифру от 1 до 9.");
                    a = Console.ReadLine();

                    continue;
                }
                if (b >= 1 && b <= 9)
                {
                    n = true;
                }
                else
                {
                    Console.WriteLine("Неверный ввод. Пожалуйста, введите цифру от 1 до 9.");
                    a = Console.ReadLine();
                    continue;
                }
                if (IsMoveCorrect(map, a) == false)
                {
                    Console.WriteLine("Неверный ввод. Пожалуйста, введите цифру пустой ячейки.");
                    a = Console.ReadLine();
                    continue;
                }
                else
                {
                    y = true;
                    break;
                }
                a = Console.ReadLine();
            }
            return a;
        }
        static string[,] MakeMove(string[,] map, string cellNumber, bool isZeroNow)
        {
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    if (map[i, j] == cellNumber)
                    {
                        if (isZeroNow)
                        {
                            map[i, j] = "O";
                        }
                        else
                        {
                            map[i, j] = "X";
                        }
                    }
                }
            }
            return map;
        }
        static bool HasWinner(string[,] numbers)
        {
            for (int i = 0; i < 3; i++)
            {
                for (int j = 1; j < 2; j++)
                {
                    if (numbers[i, j] == numbers[i, j - 1] && numbers[i, j] == numbers[i, j + 1])
                    {
                        return true;
                    }
                    if (numbers[j, i] == numbers[j - 1, i] && numbers[j, i] == numbers[j + 1, i])
                    {
                        return true;
                    }
                    if (numbers[0, 0] == numbers[1, 1] && numbers[1, 1] == numbers[2, 2])
                    {
                        return true;
                    }
                    if (numbers[0, 2] == numbers[1, 1] && numbers[1, 1] == numbers[2, 0])
                    {
                        return true;
                    }
                }
            }
            return false;
        }
        static bool NewGame()
        {
            Console.WriteLine("Начать новую игру?");
            string a = Console.ReadLine();
            bool v = a == "Да";
            return v;
            
        }
        static string[,] NewMap (bool a , string[,] map)
        {
            if (a)
            {

                return map = new string[3, 3]
                {
                             {"1", "2", "3"},
                             {"4", "5", "6"},
                             {"7", "8", "9"}
                };

            }
            else
            {
                return map;
            }
        } 
        static int Ii (bool a, int i)
        {
            if (a)
            {
                return 0;
            }
            else
            {
                return i;
            }
        }
    }
}
