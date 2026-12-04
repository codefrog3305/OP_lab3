using System;
using System.Diagnostics;

namespace lab2;

class Program
{
    static int maxElements = 10;
    static int Input()
    {
        int choice;
        Console.Write("Выберите пункт из меню выше: ");
        while((!int.TryParse(Console.ReadLine(), out choice)))
        {
            Console.Clear();
            Console.WriteLine("Ошибка формата! Введите число!");
            Menu();
        }
        return choice;
    }
    static bool Menu()
    {
        //Console.Clear();
        Console.WriteLine("----------------Welcome to LAB2----------------");
        Console.WriteLine("[ ] 1. Игра-отгадайка");
        Console.WriteLine("[ ] 2. Об авторе");
        Console.WriteLine("[ ] 3. Сортировка массива");
        Console.WriteLine("[ ] 4. Убить программу (выйти)");
        Console.WriteLine("[ ] 5. Простой математический тест");

        switch (Input())
        {
            case 1: Game(); break;
            case 2: Info(); break;
            case 3: ArrSort(); break;
            case 4: return Exit();
            case 5: MathTest(); break;
            default: Console. Clear(); Console.WriteLine("Введите число из списка!"); return false;
        }
        return false;
    }
    static void Game()
    {
        Console.Clear();
        Console.WriteLine("-----------Welcome to OTGADAIKA-GAME-----------");
        Console.WriteLine("Вам предстоит решить следующее уравнение с точностью до сотых: (sin(3π)/4 + a/3)^2 + √cos(b)");
        const double pi = Math.PI;
        double f,
            b = 0,
            a;

        Console.Write("Введите число a = ");
        while (!double.TryParse(Console.ReadLine(), out a))
        {
            Console.WriteLine("Введите вещественное число!");
        }

        bool validB = false;

        while (!validB)
        {
            Console.Write("Введите число b = ");
            while (!double.TryParse(Console.ReadLine(), out b))
            {
                Console.WriteLine("Введите вещественное число!");
            }
            if (Math.Cos(b) >= 0)
            {
                validB = true;
            }
            else
            {
                Console.WriteLine("Cos(b) < 0, корень не извлекается. Введите другое значение!");
            }
        }

        f = Math.Pow(Math.Sin(((3 * pi) / 4) + (a / 3)), 2) + Math.Sqrt(Math.Cos(b));
        bool win = false;

        for (int attempts = 3; attempts > 0; attempts--)
        {
            double assumption = 0.0;
            bool validassump = false;

            while (!validassump)
            {
                Console.WriteLine($"Введите ответ на задачу с точностью до сотых (попыток осталось {attempts}):");
                Console.Write($"(sin(3π)/4 + {a}/3)^2 + √cos({b}) = ");
                while (!double.TryParse(Console.ReadLine(), out assumption))
                {
                    Console.Clear();
                    Console.WriteLine("Введите вещественный разельтат с точностью до сотых!");
                    Console.WriteLine("-----------Welcome to OTGADAIKA-GAME-----------");
                    Console.WriteLine($"Введите ответ на задачу с точностью до сотых (попыток осталось {attempts}):");
                    Console.Write($"(sin(3π)/4 + {a}/3)^2 + √cos({b}) = ");
                }
                validassump = true;
            }
            if (Math.Round(assumption, 2) == Math.Round(f, 2))
            {
                win = true;
                Console.Clear();
                Console.WriteLine("Отлично! Ваш ответ верный!");
                Console.WriteLine($"{assumption:F2}" + " = " + $"{f:F2}");
                Console.WriteLine("Нажмите любую кнопку чтобы вернуться в главное меню!");
                Console.ReadKey();
                Console.Clear();
                break;
            }
            else
            {
                Console.Clear();
                Console.WriteLine("Ой! Вы не отгадали!");
                Console.WriteLine("-----------Welcome to OTGADAIKA-GAME-----------");
            }
        }
        if (!win)
        {
            Console.WriteLine($"У вас закончились поптыки! Ответом было число {f:F2}");
            Console.WriteLine("Нажмите любую кнопку чтобы вернуться в главное меню!");
            Console.ReadKey();
            Console.Clear();
            Menu();
        }
        return;
    }
    static void ArrSort()
    {
        Console.Clear();
        Console.WriteLine("--------------Welcome to ARR SORT--------------");
        int n;
        Console.WriteLine("Введите размер массива: ");
        while(!int.TryParse(Console.ReadLine(), out n)||(n > maxElements)||(n <= 0))
        {
            Console.WriteLine($"Введите целочисленное значение, лежащее в промежутке от 1 до {maxElements}!");
        }
        int[] arr1 = new int[n];
        int[] arr2 = new int [n];
        Random rnd = new Random();
        Console.WriteLine("Массив до сортировки: ");
        for (int i = 0; i < n; i++)
        {
            arr1[i] = rnd.Next(-20,21);
            Console.Write(arr1[i] + " ");
            arr2[i] = arr1[i];
        }

        Stopwatch sw1 = Stopwatch.StartNew();   //начало замера скорость и конец для ГС
        GnomeSort(arr1);
        sw1.Stop();

        Stopwatch sw2 = Stopwatch.StartNew();   //начало замера скорость и конец для СП
        CocktailSort(arr2);
        sw2.Stop();

        Console.Write("\n-----------------------------------------------\nМассив после гномьей сортировки: ");
        for (int i = 0; i < n; i++)
        {
            Console.Write(arr1[i] + " ");
        }
        Console.WriteLine("\nВремя, затраченное на сортировку - " + sw1.ElapsedMilliseconds + "мс.");
        Console.WriteLine("\nМассив после сортировки перестановкой:");
        for (int i = 0; i < n; i++)
        {
            Console.Write(arr2[i] + " ");
        }
        Console.WriteLine("\n-----------------------------------------------\nВремя, затраченное на сортировку - " + sw2.ElapsedMilliseconds + "мс.");

        if(sw1.ElapsedMilliseconds > sw2.ElapsedMilliseconds)
        {
            Console.WriteLine($"Сортировка перемешиванием лучше на {sw2.ElapsedMilliseconds - sw1.ElapsedMilliseconds}!");
        }
        else if (sw1.ElapsedMilliseconds < sw2.ElapsedMilliseconds)
        {
            Console.WriteLine($"Гномья сортировка лучше на {sw1.ElapsedMilliseconds - sw2.ElapsedMilliseconds}!");
        }
        else
        {
            Console.WriteLine("Обе сортировки заавершились одновременно!");
        }

        Console.WriteLine("\nНажмите любую кнопку чтобы вернуться в меню...");
        Console.ReadKey();
        Console.Clear();

    }
    static void GnomeSort(int[] arr)
    {
        int i = 1;
        while (i < arr.Length)
        {
            if (arr[i - 1] <= arr[i])
            {
                i++;
            }
            else
            {
                int temp = arr[i - 1];
                arr[i - 1] = arr[i];
                arr[i] = temp;
                
                i--;
                if (i == 0)
                {
                    i = 1;
                }
            }
        }
    }
    static void CocktailSort(int[] arr)
    {
        int left = 0;
        int right = arr.Length - 1;
        while (left < right)
        {
            for (int i = left; i < right; i++)
            {
            if (arr[i] > arr[i + 1])
                {
                    int temp = arr[i];
                    arr[i] = arr[i + 1];
                    arr[i + 1] = temp;
                }
            }
            right--;
            for (int i = right; i > left; i--)
            {
                if (arr[i - 1] > arr[i])
                {
                    int temp = arr[i];
                    arr[i] = arr[i - 1];
                    arr[i - 1] = temp;
                }
            }
            left++;
        }
    }
    
    static bool Exit()
    {
        Console.Clear();
        Console.WriteLine("-------------Welcome to  EXIT MENU-------------");
        Console.WriteLine("Вы хотите покинуть программу? (Y/N)");
        char goback = 'N';
        while (!char.TryParse(Console.ReadLine(), out goback) || (goback != 'Y' && goback != 'N'))
        {
            Console.Clear();
            Console.WriteLine("Введите Y,N");
            Console.WriteLine("-------------Welcome to  EXIT MENU-------------");
            Console.WriteLine("Вы хотите покинуть программу? (Y/N)");
        }
        if (goback == 'Y' || goback == 'y')
        {
            Console.Clear();
            Console.WriteLine("Have a good day!");
            return true;
        }
        else if (goback == 'n' || goback == 'N')
        {
            Console.Clear();
            return false;   
        }
        Console.Clear();
        return false;
    }
    static void MathTest()          //исправить поломанный вывод при вводе некорректного значения
    {
        Console.Clear();
        Console.WriteLine("------------Welcome to  EASY MATH TEST------------");
        Random rnd = new Random();
        int count = 0;
        double ans;

        for (int i = 0; i < 3; i++)
        {
            int operation = rnd.Next(1, 5);
            double a = rnd.Next(-10, 11);
            double b = rnd.Next(-10, 11);
            
            if (operation == 4 && b == 0) b = 1; 

            char operationSymbol = ' ';
            double correctAnswer = 0;

            switch (operation)
            {
                case 1: operationSymbol = '+'; correctAnswer = a + b; break;
                case 2: operationSymbol = '-'; correctAnswer = a - b; break;
                case 3: operationSymbol = '*'; correctAnswer = a * b; break;
                case 4: operationSymbol = '/'; correctAnswer = a / b; break;
            }

            Console.Write($"{a} {operationSymbol} {b} = ");
            while (!double.TryParse(Console.ReadLine(), out ans))
            {
                Console.Clear();
                Console.WriteLine("Введите число!");
                Console.Write($"{a} {operationSymbol} {b} = ");
            }

            if (Math.Round(ans, 2) == Math.Round(correctAnswer, 2))
            {
                count++;
            }
        }
        Console.Clear();
        if (count == 1)
        {
            Console.WriteLine($"Поздравляю! Вы правильно ответили на 1 вопрос!\nУ вас отличный потенциал!");
            Console.WriteLine("Нажмите любую кнопку чтобы выйти в главное меню!");
            Console.ReadKey();
            Console.Clear();
        }
        else if (count == 2)
        {
            Console.WriteLine($"Поздравляю! Вы правильно ответили на 2 вопроса!\nВы очень хороши в математике!");
            Console.WriteLine("Нажмите любую кнопку чтобы выйти в главное меню!");
            Console.ReadKey();
            Console.Clear();
        }
        else if (count == 3)
        {
            Console.WriteLine("Так держать! Вы ответили на все вопросы!\nВы настоящий математик!");
            Console.WriteLine("Нажмите любую кнопку чтобы выйти в главное меню!");
            Console.ReadKey();
            Console.Clear();
        }
        else if (count == 0)
        {
            Console.WriteLine("В этот раз вы ответили на 0 вопросов!\nНо в следующий раз у вас точно получиться улучшить свой результат!");
            Console.WriteLine("Нажмите любую кнопку чтобы выйти в главное меню!");
            Console.ReadKey();
            Console.Clear();
        }
    }
    static void Info()  //привести Info в приемлимый вид;
    {
        Console.Clear();
        Console.WriteLine("Код нописан\nстудентом группы 6103-090301D\nИльяшенко Вячеславом Дмитриевичем");
        Console.ReadKey();
        Console.Clear();
    }
    static void Main()
    {
        bool isRunning = true;
        while(isRunning)
        {
            if(Menu())
            {
                isRunning = false;
            }
        }
    }
}