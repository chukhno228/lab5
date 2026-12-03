// Тема: Лабораторна робота №5.
// Оброблення одновимірних масивів і матриць
// Виконала студентка Чухно К. Р.
// Факультет ІТ, курс 2, група 6.04.G20.010.25.1
// Варіант 11
//
// ОПИС ПРОГРАМИ:
// Частина 1. Сформувати вектор H з 10 елементів, вивести його
//            на екран і знайти суму першого і другого елемента.
// Частина 2. Сформувати матрицю J з 2 рядків і 7 стовпців і знайти
//            добуток додатних елементів, не більших п'яти.
// Масиви формуються або заданими в програмі значеннями
// (контрольний приклад), або випадковими числами від -10 до 10.
// Вхід:  спосіб формування масивів (1 або 2)
// Вихід: вектор H, сума H[0] + H[1], матриця J, добуток
//        і кількість елементів J, для яких 0 < J[i,j] <= 5

using System;
using System.Text;

namespace Lab_5_arrays
{
    class Program
    {
        static void Main(string[] args)
        {
            // щоб українські літери нормально виводились
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            const int N = 10;           // розмір вектора
            const int ROWS = 2, COLS = 7; // розмір матриці
            double[] H = new double[N];
            double[,] J = new double[ROWS, COLS];
            int choice;

            Console.WriteLine("Лабораторна робота №5, варіант 11");
            Console.WriteLine("Виконала: Чухно К. Р., група 6.04.G20.010.25.1");
            Console.WriteLine("Дата і час запуску: " + DateTime.Now);
            Console.WriteLine();
            Console.WriteLine("Як сформувати масиви?");
            Console.WriteLine("  1 - задані в програмі значення (контрольний приклад)");
            Console.WriteLine("  2 - випадкові числа від -10 до 10");
            Console.Write("Ваш вибір: ");
            choice = Convert.ToInt32(Console.ReadLine());

            if (choice == 1)
            {
                // пряме присвоювання значень
                H = new double[] { 3.5, -1.2, 7, 0.8, -4.5, 2, 9.1, -6, 5.5, 1 };
                J = new double[,] { { 2, -3, 6, 4.5, 0, -1, 5 },
                                    { 7, 1.5, -2, 3, 10, 0.5, -8 } };
            }
            else
            {
                Random rnd = new Random();
                for (int i = 0; i < N; i++)
                    H[i] = Math.Round(rnd.NextDouble() * 20 - 10, 1);
                for (int i = 0; i < ROWS; i++)
                    for (int j = 0; j < COLS; j++)
                        J[i, j] = Math.Round(rnd.NextDouble() * 20 - 10, 1);
            }

            // ---------- Частина 1: одновимірний масив
            Console.WriteLine();
            Console.WriteLine("Частина 1. Вектор H:");
            for (int i = 0; i < N; i++)
                Console.Write("{0,6}", H[i]);
            Console.WriteLine();

            // перший елемент має індекс 0, другий індекс 1
            double sum = H[0] + H[1];
            Console.WriteLine("Сума першого і другого елемента: {0} + ({1}) = {2}", H[0], H[1], sum);

            // ---------- Частина 2: матриця
            Console.WriteLine();
            Console.WriteLine("Частина 2. Матриця J ({0} x {1}):", ROWS, COLS);
            for (int i = 0; i < ROWS; i++)
            {
                for (int j = 0; j < COLS; j++)
                    Console.Write("{0,6}", J[i, j]);
                Console.WriteLine();
            }

            double product = 1;   // для добутку початкове значення 1
            int count = 0;        // скільки елементів увійшло в добуток
            for (int i = 0; i < ROWS; i++)
            {
                for (int j = 0; j < COLS; j++)
                {
                    if (J[i, j] > 0 && J[i, j] <= 5)
                    {
                        product = product * J[i, j];
                        count++;
                    }
                }
            }

            Console.WriteLine("Кількість додатних елементів, не більших 5: " + count);
            if (count > 0)
                Console.WriteLine("Їх добуток: " + product);
            else
                Console.WriteLine("Таких елементів немає, добуток не обчислюється");

            Console.WriteLine();
            Console.Write("Для завершення програми натисніть <Enter>");
            Console.ReadLine();
        }
    }
}
