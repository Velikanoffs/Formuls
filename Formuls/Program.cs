using System;
using System.Linq;

class Program
{
    // 7.4 Максимум трех выражений
    static double MaxOfThreeExpressions(double a, double b)
    {
        double x = Math.Pow(Math.Cos(a + b), 2);
        double y = Math.Sin(a + b);
        double z = a / b;
        return Math.Max(x, Math.Max(y, z));
    }

    // 7.9 Подсчет числа в массиве
    static int CountNumberInArray(int[] array, int n)
    {
        return array.Count(x => x == n);
    }

    // 7.10 Подсчет символа в строке
    static int CountCharInString(string text, char symbol)
    {
        return text.Count(c => c == symbol);
    }

    // 7.11 Максимум и количество максимумов
    static (int maxValue, int count) FindMaxAndCount(int[] array)
    {
        int max = array.Max();
        int count = array.Count(x => x == max);
        return (max, count);
    }

    // 7.16 Замена диагонали матрицы на нули
    static void ReplaceMatrixDiagonal(int[,] matrix)
    {
        int size = matrix.GetLength(0);
        for (int i = 0; i < size; i++)
            matrix[i, i] = 0;
    }

    // 7.17 Замена отрицательных элементов на единицы
    static void ReplaceNegativesWithOnes(int[,] matrix)
    {
        int size = matrix.GetLength(0);
        for (int i = 0; i < size; i++)
            for (int j = 0; j < size; j++)
                if (matrix[i, j] < 0)
                    matrix[i, j] = 1;
    }

    // 7.18 Сумма минимальных по строкам
    static int SumOfRowMinimums(int[,] matrix)
    {
        int sum = 0;
        for (int i = 0; i < matrix.GetLength(0); i++)
        {
            int min = matrix[i, 0];
            for (int j = 1; j < matrix.GetLength(1); j++)
                if (matrix[i, j] < min) min = matrix[i, j];
            sum += min;
        }
        return sum;
    }

    // 7.21 Реверс строки
    static string ReverseString(string input)
    {
        char[] chars = input.ToCharArray();
        Array.Reverse(chars);
        return new string(chars);
    }

    // 7.22 Добавление префикса
    static string AddPrefixToString(string input)
    {
        return "++++-----" + input;
    }

    // 7.23 Генерация строки из символов
    static string GenerateCharString(char symbol, int k)
    {
        return new string(symbol, k);
    }

    // 7.24 Сумма первых n элементов
    static int SumFirstNElements(int[] array, int n)
    {
        return array.Take(n).Sum();
    }

    static void Main()
    {
        // Примеры использования функций:
        Console.WriteLine(MaxOfThreeExpressions(1, 2));

        int[] arr = { 1, 2, 3, 4, 2, 5, 2 };
        Console.WriteLine(CountNumberInArray(arr, 2));

        Console.WriteLine(CountCharInString("hello world", 'l'));

        var (max, count) = FindMaxAndCount(arr);
        Console.WriteLine($"Max: {max}, Count: {count}");

        int[,] matrix = { { 1, 2, 3 }, { 4, 5, 6 }, { 7, 8, 9 } };
        ReplaceMatrixDiagonal(matrix);

        Console.WriteLine(ReverseString("abcdef"));
        Console.WriteLine(AddPrefixToString("test"));
        Console.WriteLine(GenerateCharString('X', 5));
        Console.WriteLine(SumFirstNElements(arr, 3));
    }
}