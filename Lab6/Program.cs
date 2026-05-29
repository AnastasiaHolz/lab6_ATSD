using System;
using System.Diagnostics;
using System.Linq;

class Program
{
    static Random random = new Random();

    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Console.WriteLine("ДОСЛІДЖЕННЯ АЛГОРИТМІВ СОРТУВАННЯ\n");

        int[] sizes = { 100, 1000, 5000 };

        foreach (int size in sizes)
        {
            Console.WriteLine($"Розмір масиву: {size}");

            int[] baseArray = GenerateArray(size);

            long radixTime = MeasureTime(() =>
            {
                int[] arr = (int[])baseArray.Clone();
                RadixSort(arr);
            });

            long bubbleTime = MeasureTime(() =>
            {
                int[] arr = (int[])baseArray.Clone();
                BubbleSort(arr);
            });

            Console.WriteLine($"Radix Sort:  {radixTime} нс");
            Console.WriteLine($"Bubble Sort: {bubbleTime} нс");
            Console.WriteLine(new string('-', 40));
        }

        ThirdLevelExperiment();
    }

    static int[] GenerateArray(int size)
    {
        int[] arr = new int[size];

        for (int i = 0; i < size; i++)
            arr[i] = random.Next(0, 100000);

        return arr;
    }

    static long MeasureTime(Action action)
    {
        const int repeats = 5;

        // прогрів JIT
        action();

        long totalNs = 0;

        for (int i = 0; i < repeats; i++)
        {
            var sw = Stopwatch.StartNew();
            action();
            sw.Stop();

            totalNs += sw.ElapsedTicks * 1_000_000_000 / Stopwatch.Frequency;
        }

        return totalNs / repeats;
    }

    static void BubbleSort(int[] arr)
    {
        int n = arr.Length;

        for (int i = 0; i < n - 1; i++)
        {
            bool swapped = false;

            for (int j = 0; j < n - i - 1; j++)
            {
                if (arr[j] > arr[j + 1])
                {
                    (arr[j], arr[j + 1]) = (arr[j + 1], arr[j]);
                    swapped = true;
                }
            }

            if (!swapped) break;
        }
    }

    static void RadixSort(int[] arr)
    {
        int max = arr.Max();

        for (int exp = 1; max / exp > 0; exp *= 10)
            CountingSort(arr, exp);
    }

    static void CountingSort(int[] arr, int exp)
    {
        int n = arr.Length;

        int[] output = new int[n];
        int[] count = new int[10];

        for (int i = 0; i < n; i++)
            count[(arr[i] / exp) % 10]++;

        for (int i = 1; i < 10; i++)
            count[i] += count[i - 1];

        for (int i = n - 1; i >= 0; i--)
        {
            int digit = (arr[i] / exp) % 10;
            output[--count[digit]] = arr[i];
        }

        for (int i = 0; i < n; i++)
            arr[i] = output[i];
    }

    static void ThirdLevelExperiment()
    {
        Console.WriteLine("\nТРЕТІЙ РІВЕНЬ ДОСЛІДЖЕННЯ\n");

        int size = 10000;

        int[] bestCase = Enumerable.Range(1, size).ToArray();
        int[] worstCase = Enumerable.Range(1, size).Reverse().ToArray();
        int[] averageCase = GenerateArray(size);

        Test("Найкращий випадок", bestCase);
        Test("Середній випадок", averageCase);
        Test("Найгірший випадок", worstCase);
    }

    static void Test(string title, int[] data)
    {
        Console.WriteLine(title);

        long radixTime = MeasureTime(() =>
        {
            int[] arr = (int[])data.Clone();
            RadixSort(arr);
        });

        long bubbleTime = MeasureTime(() =>
        {
            int[] arr = (int[])data.Clone();
            BubbleSort(arr);
        });

        Console.WriteLine($"Radix Sort:  {radixTime} нс");
        Console.WriteLine($"Bubble Sort: {bubbleTime} нс");
        Console.WriteLine(new string('-', 40));
    }
}