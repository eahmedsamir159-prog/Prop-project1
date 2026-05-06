using System;
class Program
{
    static void Main()
    {
        Console.WriteLine("1 - Statistics");
        Console.WriteLine("2 - Outliers");
        Console.Write("Choose: ");
        int choice = int.Parse(Console.ReadLine());

        double[] data = {
            115, 182, 191, 31, 196, 1099, 5, 172, 10, 179,
            83, 21, 20, 21, 186, 177, 195, 193, 188, 199,
            62, 109, 105, 183, 110
        };
        Array.Sort(data);
        int n = data.Length;

        if (choice == 1)
        {
            RunStatistics(data, n);
        }
        else if (choice == 2)
        {
            RunOutliers(data, n);
        }
        else
        {
            Console.WriteLine("Invalid choice");
        }
    }
    static void RunStatistics(double[] data, int n)
    {
        double sum = 0;
        for (int i = 0; i < n; i++)
            sum += data[i];

        double mean = sum / n;
        double median = GetMedian(data);

        double mode = data[0];
        int maxCount = 1;

        for (int i = 0; i < n; i++)
        {
            int count = 0;
            for (int j = 0; j < n; j++)
            {
                if (data[i] == data[j])
                    count++;
            }

            if (count > maxCount)
            {
                maxCount = count;
                mode = data[i];
            }
        }

        double variance = 0;
        for (int i = 0; i < n; i++)
            variance += Math.Pow(data[i] - mean, 2);

        variance /= n;
        double stdDev = Math.Sqrt(variance);

        double Q1, Q2, Q3;
        Q2 = median;

        if (n % 2 == 0)
        {
            Q1 = GetMedian(SubArray(data, 0, n / 2));
            Q3 = GetMedian(SubArray(data, n / 2, n / 2));
        }
        else
        {
            Q1 = GetMedian(SubArray(data, 0, n / 2));
            Q3 = GetMedian(SubArray(data, n / 2 + 1, n / 2));
        }
        double range = data[n - 1] - data[0];
        double IQR = Q3 - Q1;
        double P20 = data[(int)(0.2 * (n - 1))];
        double P50 = median;
        Console.WriteLine("\n--- Statistics ---");
        Console.WriteLine("Mean = " + mean);
        Console.WriteLine("Median = " + median);
        Console.WriteLine("Mode = " + mode);
        Console.WriteLine("Variance = " + variance);
        Console.WriteLine("Std Dev = " + stdDev);
        Console.WriteLine("P20 = " + P20);
        Console.WriteLine("P50 = " + P50);
        Console.WriteLine("Q1 = " + Q1);
        Console.WriteLine("Q2 = " + Q2);
        Console.WriteLine("Q3 = " + Q3);
        Console.WriteLine("Range = " + range);
        Console.WriteLine("IQR = " + IQR);
        Console.WriteLine("Sum = " + sum);
    }

    static void RunOutliers(double[] data, int n)
    {
        double Q1, Q3;

        if (n % 2 == 0)
        {
            Q1 = GetMedian(SubArray(data, 0, n / 2));
            Q3 = GetMedian(SubArray(data, n / 2, n / 2));
        }
        else
        {
            Q1 = GetMedian(SubArray(data, 0, n / 2));
            Q3 = GetMedian(SubArray(data, n / 2 + 1, n / 2));
        }

        double IQR = Q3 - Q1;
        double lower = Q1 - 1.5 * IQR;
        double upper = Q3 + 1.5 * IQR;

        Console.WriteLine("\n--- Outliers ---");

        for (int i = 0; i < n; i++)
        {
            if (data[i] < lower || data[i] > upper)
                Console.WriteLine(data[i] + " Outlier");
            else
                Console.WriteLine(data[i] + " Normal");
        }
    }

    static double GetMedian(double[] arr)
    {
        int n = arr.Length;

        if (n % 2 == 0)
            return (arr[n / 2] + arr[n / 2 - 1]) / 2.0;
        else
            return arr[n / 2];
    }

    static double[] SubArray(double[] data, int index, int length)
    {
        double[] result = new double[length];
        Array.Copy(data, index, result, 0, length);
        return result;
    }
}