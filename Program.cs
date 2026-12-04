using System;
using System.Diagnostics;

namespace GuessAnswerApp
{
    class Program
    {
        static void Main(string[] args)
        {
            bool exit = false;

            while (exit == false)
            {
                Console.Clear();
                Console.WriteLine("1.Отгадай ответ");
                Console.WriteLine("2.Об авторе");
                Console.WriteLine("3.Сортировка массива");
                Console.WriteLine("4.Выход");

                int menuChoice = 0;
                bool menuOk = false;

                while (menuOk == false)
                {
                    Console.Write("Ваш выбор: ");
                    string vvod = Console.ReadLine();

                    bool isParseOk = int.TryParse(vvod, out menuChoice);

                    if (isParseOk == true && menuChoice >= 1 && menuChoice <= 4)
                    {
                        menuOk = true;
                    }
                    else
                    {
                        Console.WriteLine("Ошибка.Введите 1, 2, 3 или 4");
                    }
                }

                switch (menuChoice)
                {
                    case 1:
                        Game();
                        break;

                    case 2:
                        Author();
                        break;
                    case 3:
                        SortArray();
                        break;
                    case 4:
                        exit=ExitProgram();
                        break;
                }
            }
        }
        static void Author()
        {
            Console.WriteLine("ФИО: Поздеева Ксения Александровна");
            Console.WriteLine("Группа: 6102 - 090301D");
            Console.WriteLine("Нажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
        static void SortArray()
        {
            Console.Clear();
            int[] arr = GenerateArray();
            int[] newArr = new int[arr.Length];
            Array.Copy(arr, newArr, newArr.Length);

            Console.WriteLine();
            Stopwatch stopwatch = Stopwatch.StartNew();
            InsertionSort(arr);
            stopwatch.Stop();
            Console.WriteLine();
            Console.WriteLine($"Время выполнения сортировки Вставками: {stopwatch.Elapsed}");

            stopwatch = Stopwatch.StartNew();
            ShellSort(newArr);
            stopwatch.Stop();
            Console.WriteLine();
            Console.WriteLine($"Время выполнения сортировки Шелла: {stopwatch.Elapsed}");
            Console.WriteLine("Нажмите любую клавишу для возврата в меню");
            Console.ReadKey();
        }
        static bool ExitProgram()
        {
            bool exit = false;
            bool answerOk = false;

            while (answerOk == false)
            {
                Console.Write("Выйти ? (д / н) : ");
                string otvet = Console.ReadLine();

                if (otvet == "д")
                {
                    exit = true;
                    answerOk = true;
                }
                else if (otvet == "н")
                {
                    answerOk = true;
                }
                else
                {
                    Console.WriteLine("Ошибка.Введите 'д' или 'н'");
                }
            }
            return exit;
        }
        public static void ShowArray(int[] arr)
        {

            for (int i = 0; i < arr.Length; i++)
            {
                System.Console.Write(arr[i] + " ");
            }
        }
        public static int[] GenerateArray()
        {
            int size = -1;
            while (size < 0)
            {
                Console.Write("Введите размер массива: ");
                if (!int.TryParse(Console.ReadLine(), out size))
                {
                    size = -1;
                    Console.WriteLine("Введено не число");
                }
                else if (size > 1000)
                {
                    size = -1;
                    Console.WriteLine("Массивы не могут быть выведены на экран, так как длина массива больше 1000");
                }
            }
            Console.WriteLine();
            int[] arr = new int[size];
            Random random = new Random();
            for (int i = 0; i < size; i++)
            {
                arr[i] = random.Next(-100,100);
            }
            return arr;
        }

        public static void ShellSort(int[] array)
        {
            int n = array.Length;

            for (int step = n / 2; step > 0; step /= 2)
            {
                for (int i = step; i < n; i++)
                {
                    int key = array[i];
                    int j = i;

                    while (j >= step && array[j - step] > key)
                    {
                        array[j] = array[j - step];
                        j -= step;
                    }

                    array[j] = key;
                }
            }
        }

        static void InsertionSort(int[] arr)
        {
            int n = arr.Length;
            for (int i = 1; i < n; i++)
            {
                int key = arr[i];
                int j = i - 1;

                while (j >= 0 && arr[j] > key)
                {
                    arr[j + 1] = arr[j];
                    j--;
                }
                arr[j + 1] = key;
            }
        }
        static void Game()
        {
            Console.Clear();
            Console.WriteLine("Отгадай ответ");

            double correct = 0;
            bool vvodChiselOk = false;

            while (vvodChiselOk == false)
            {
                Console.Write("Введите число a: ");
                string a = Console.ReadLine();
                Console.Write("Введите число b: ");
                string b = Console.ReadLine();
                Console.WriteLine();

                if (double.TryParse(a, out double a1) && double.TryParse(b, out double b1))
                {
                    double cos = Math.Pow(Math.Cos(a1 * (Math.PI / 180)), 3);
                    if (a1 % 180 != 90)
                    {
                        double sqrt = Math.Sqrt(b1 + Math.Sin(a1 * (Math.PI / 180)));
                        if (sqrt > 0)
                        {
                            double res = Math.Log((Math.Sqrt(b1 + Math.Sin(a1 * (Math.PI / 180))) / Math.Pow(Math.Cos(a1 * (Math.PI / 180)), 3)), b1);

                            correct = Math.Round(res, 2);
                            vvodChiselOk = true;
                        }
                        else
                        {
                            Console.WriteLine("Невозможно вычислить корень отрицательного числа");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Деление на ноль невозможно");
                    }
                }
                else
                {
                    Console.WriteLine("Введено не число");
                }
            }

            Console.WriteLine("У вас 3 попытки");

            int triesCounter = 3;
            bool winOrLose = false;

            while (winOrLose == false && triesCounter > 0)
            {
                double otvetUser = 0;
                bool isUserAnswerOk = false;

                while (isUserAnswerOk == false)
                {
                    Console.Write("Ваш ответ: ");
                    string vvodOtvet = Console.ReadLine();
                    bool parseAnswer = double.TryParse(vvodOtvet, out otvetUser);

                    if (parseAnswer == false)
                    {
                        Console.WriteLine("Ошибка.Введите число");
                    }
                    else
                    {
                        isUserAnswerOk = true;
                    }
                }

                otvetUser = Math.Round(otvetUser, 2);

                if (otvetUser == correct)
                {
                    Console.WriteLine("Верно.Вы выиграли");
                    winOrLose = true;
                }
                else
                {
                    triesCounter = triesCounter - 1;

                    if (triesCounter > 0)
                    {
                        Console.WriteLine("Неверно.Осталось попыток: " + triesCounter);
                    }
                    else
                    {
                        Console.WriteLine("Вы проиграли.Правильный ответ: " + correct);
                    }
                }
            }

            Console.WriteLine("Нажмите любую клавишу для возврата в меню");
            Console.ReadKey();
        }
    }
}