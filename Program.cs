using System;

class Program
{
    static void Main()
    {
        // --- Задание 1: Числа Фибоначчи ---
        int[] fibonacci = { 0, 1, 1, 2, 3, 5, 8, 13 };

        // --- Задание 2: Массив месяцев ---
        string[] months = 
        { 
            "January", "February", "March", "April", 
            "May", "June", "July", "August", 
            "September", "October", "November", "December" 
        };

        // --- Задание 3: Двумерный массив (матрица 3x3) ---
        // Строка 1: 2^1, 3^1, 4^1
        // Строка 2: 2^2, 3^2, 4^2
        // Строка 3: 2^3, 3^3, 4^3
        int[,] matrix = new int[3, 3] 
        {
            { 2, 3, 4 },
            { 4, 9, 16 },
            { 8, 27, 64 }
        };

        // --- Задание 4: Jagged array (зубчатый массив) ---
        double[][] jaggedArray = new double[3][];

        // Первый подмассив: числа от 1 до 5
        jaggedArray[0] = new double[] { 1, 2, 3, 4, 5 };

        // Второй подмассив: константы e и pi
        jaggedArray[1] = new double[] { Math.E, Math.PI };

        // Третий подмассив: десятичные логарифмы 1, 10, 100, 1000
        jaggedArray[2] = new double[] 
        { 
            Math.Log10(1), 
            Math.Log10(10), 
            Math.Log10(100), 
            Math.Log10(1000) 
        };
        
        // Переходим к Задаче Б...
        ExecuteTaskB();
    }

    static void ExecuteTaskB()
    {
        int[] array = { 1, 2, 3, 4, 5 };
        int[] array2 = { 7, 8, 9, 10, 11, 12, 13 };

        // --- Задание 5: Копирование первых 3-х элементов ---
        // Параметры: (откуда, с какого индекса, куда, в какой индекс, сколько элементов)
        Array.Copy(array, 0, array2, 0, 3);

        // --- Задание 6: Изменение размера массива в два раза ---
        int newSize = array.Length * 2;
        Array.Resize(ref array, newSize);

        // Проверка результата для Задания 6
        Console.WriteLine($"Новый размер первого массива: {array.Length}");
    }
}
