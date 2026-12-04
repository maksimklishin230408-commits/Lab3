using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.Design;
using System.Net.NetworkInformation;
using System.Diagnostics;
namespace Project
{
    class Program
    {
        const double Pi = Math.PI;
        //2 пункт(метод)
        static void TextAuthor()
        {
            Console.WriteLine("Клишин Максим Алексеевич.");
            Console.WriteLine("Студент группы: 6103-090301-D.");
        }
        //3 пункт (метод)
        static bool Exit()
        {
            Console.Write("Выйти из меню?(д/н):");
            string answer = Console.ReadLine();
            while (answer != "д" && answer != "н")
            {
                Console.WriteLine("Ошибка ввода: введите 'д' или 'н'");
                Console.Write("Выйти из меню?(д/н):");
                answer = Console.ReadLine();

            }
            if (answer == "д")
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        //универсальный метод ввода числа:
        static double UniversalDouble(string text)
        {

            Console.Write(text);
            double value;
            bool ok = double.TryParse(Console.ReadLine(), out value);
            while (!ok)
            {
                Console.WriteLine("Это не число!");

                Console.Write(text);
                ok = double.TryParse(Console.ReadLine(), out value);

            }
            return value;
        }
        //1 пункт для а(метод)   
        static double ProverkaA(string text)
        {
            double a = UniversalDouble(text);
            while (Math.Abs(Math.Sin(a) + 1) < 1e-10)
            {
                Console.WriteLine("Ошибка ввода.Недопустимое значение для числа 'a'.");
                a = UniversalDouble(text);
            }
            return a;
        }
        //1 пункт для b(метод)   
        static double ProverkaB(string text)
        {
            double b = UniversalDouble(text);
            while (b <= 0)
            {
                Console.WriteLine("Ошибка ввода.Недопустимое значение для числа 'b'.");
                b = UniversalDouble(text);
            }
            return b;
        }
        //1 пункт для формулы(метод)
        static double Formula(double a, double b)
        {
            return double.Pi * ((Math.Log(Math.Pow(b, 5))) / (Math.Sin(a) + 1));

        }
        //1 пункт для игры угадайки
        static void GuessAnswer(double secret)
        {
            int attemptsLeft = 3;
            bool success = false;

            while (attemptsLeft > 0 && !success)
            {
                double input = UniversalDouble("Введите ответ:");
                if (Math.Round(input, 2) == Math.Round(secret, 2))

                {
                    success = true;
                }
                else
                {
                    attemptsLeft = attemptsLeft - 1;
                    Console.WriteLine($"Неверно. Осталось попыток: {attemptsLeft}");
                }


            }
            if (success)
            {
                Console.WriteLine("Ответ верный!!!");

            }
            else
            {
                Console.WriteLine("Попытки закончились.");

            }
        }
        //Метод игры(1 пункт игра все вместе)
        static void PlayGame()
        {
            double a = ProverkaA("Введите число 'a':");
            double b = ProverkaB("Введите число 'b':");
            double f = Formula(a, b);
            GuessAnswer(f);
        }
        static void SortMenu()
        {
            int readdlina = ReadLength("Введите длину: ");
            int[] masiv = CreateArray(readdlina);
            int[] copy_masiv = CopyArray(masiv);
            int[] copy_masiv2 = CopyArray(masiv);
            Console.WriteLine("Исходный массив:");
            PrintArray(masiv);

            Stopwatch sw = new Stopwatch();

            sw.Start();
            SortirovkaPyzir(copy_masiv);
            sw.Stop();
            PrintTime("Сортировка пузырьком", sw);

            sw.Restart();
            SortirovkaVstavkami(copy_masiv2);
            sw.Stop();
            PrintTime("Сортировка вставками", sw);

            Console.WriteLine("Массив после сортировки пузырьком:");
            PrintArray(copy_masiv);
            Console.WriteLine("Массив после сортировки вставками:");
            PrintArray(copy_masiv2);

        }
        //Пункт 4(ввод длины)
        static int ReadLength(string text)
        {
            Console.Write(text);
            int dlina;
            bool ok = int.TryParse(Console.ReadLine(), out dlina);
            while (!ok || dlina <= 0)
            {
                Console.WriteLine("Некорректный ввод, попробуйте еще раз!");

                Console.Write(text);
                ok = int.TryParse(Console.ReadLine(), out dlina);

            }
            return dlina;
        }
        //Метод заполняет массив
        static int[] CreateArray(int dlina)
        {
            Random rnd = new Random();
            int[] res = new int[dlina];
            for (int k = 0; k < dlina; k++)
            {
                res[k] = rnd.Next(-100, 100);
            }
            return res;
        }
        //Метод вывода массива
        static void PrintArray(int[] x)
        {



            if (x.Length > 10)
            {
                Console.WriteLine("Массивы не могут быть выведены на экран, так как длина массива больше 10");
            }
            else
            {
                for (int k = 0; k < x.Length; k++)
                {
                    Console.WriteLine(x[k] + " ");
                }

                Console.WriteLine();
            }


        }
        //Сортировка пузырьком
        static int[] SortirovkaPyzir(int[] arr)
        {


            for (int pass = 0; pass < arr.Length - 1; pass++)
            {
                for (int i = 0; i < arr.Length - 1; i++)
                {
                    if (arr[i] > arr[i + 1])
                    {
                        int smena = arr[i];
                        arr[i] = arr[i + 1];
                        arr[i + 1] = smena;
                    }
                }

            }
            return arr;


        }


        //Копирование массива
        static int[] CopyArray(int[] arr)
        {
            int[] copy_arr = new int[arr.Length];
            for (int y = 0; y < copy_arr.Length; y++)
            {
                copy_arr[y] = arr[y];
            }
            return copy_arr;

        }

        static int[] SortirovkaVstavkami(int[] arr)
        {
            for (int i = 1; i < arr.Length; i++)
            {
                int current = arr[i];
                int j = i - 1;

                while (j >= 0 && arr[j] > current)
                {
                    arr[j + 1] = arr[j];
                    j--;

                }

                arr[j + 1] = current;
            }
            return arr;
        }

        static void PrintTime(string name, Stopwatch sw)
        {
            Console.WriteLine(name + ": " + sw.Elapsed.TotalMilliseconds + " мс");
        }

        static void Main(string[] args)
        {

            bool running = true;
            while (running)
            {
                Console.WriteLine("1. Отгадай ответ.");
                Console.WriteLine("2. Об авторе.");
                Console.WriteLine("3. Сортировка массива.");
                Console.WriteLine("4. Выход.");
                Console.Write("Ваш выбор:");
                string choice = Console.ReadLine();
                switch (choice)
                {
                    case "1":
                        PlayGame();
                        break;

                    case "2":
                        TextAuthor();
                        break;
                    case "3":
                        SortMenu();

                        break;
                    case "4":
                        if (Exit())
                        {
                            running = false;
                        }
                        break;
                    default:
                        Console.WriteLine("Такого пункта нет");

                        break;






                }
            }
        }
    }
}
