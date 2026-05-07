using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace probability
{
    internal class Program
    {
        static void Main(string[] args)
        {//  تخزين الأرقام المطلوبة في مصفوفة
            double[] data = { 115, 182, 191, 31, 196, 1099, 5, 172, 10, 179, 83, 21, 20, 21, 186, 177, 195, 193, 188, 199, 62, 109, 105, 183, 110 };
            int n = data.Length;

            // ترتيب الأرقام  لحساب الوسيط 
            Array.Sort(data);

            // --- الجزء الأول: حساب المقاييس الإحصائية   ---

            //  Mean (الوسط الحسابي)
            double sum = 0;
            foreach (double x in data) sum += x;
            double mean = sum / n;

            //  Mode (المنوال - الرقم الأكثر تكراراً)
            double mode = data[0];
            int maxCount = 0;
            for (int i = 0; i < n; i++)
            {
                int count = 0;
                for (int j = 0; j < n; j++)
                {
                    if (data[j] == data[i]) count++;
                }
                if (count > maxCount)
                {
                    maxCount = count;
                    mode = data[i];
                }
            }

            //  Median & (vi) P50 & (viii) Q2 (الوسيط)
            double median = GetPercentile(data, 50);

            //  Variance (التباين)
            double sumSqDiff = 0;
            foreach (double x in data) sumSqDiff += Math.Pow(x - mean, 2);
            double variance = sumSqDiff / n;

            //  P20 (الشريحة 20%)
            double p20 = GetPercentile(data, 20);

            // (vii) & (ix) Third Quartile (  Q3)
            double q3 = GetPercentile(data, 75);

            // First Quartile (  Q1 - نحتاجه لحساب IQR)
            double q1 = GetPercentile(data, 25);

            //  Range (المدى: أكبر قيمة - أصغر قيمة)
            double range = data[n - 1] - data[0];

            //  Interquartile Range (IQR)
            double iqr = q3 - q1;

            //  Standard Deviation (الانحراف المعياري)
            double stdDev = Math.Sqrt(variance);

            //  Summation of Divisions (مجموع الانحرافات عن الوسط)
            double sumDiv = 0;
            foreach (double x in data) sumDiv += (x - mean);

            // عرض نتائج الجزء الأول
            Console.WriteLine("=== Assignment 1: Statistics ===");
            Console.WriteLine($"(i) Mean: {mean:F2}");
            Console.WriteLine($"(ii) Mode: {mode}");
            Console.WriteLine($"(iii, vi, viii) Median/P50/Q2: {median}");
            Console.WriteLine($"(iv) Variance: {variance:F2}");
            Console.WriteLine($"(v) P20: {p20}");
            Console.WriteLine($"(vii, ix) Third Quartile (Q3): {q3}");
            Console.WriteLine($"(x) Range: {range}");
            Console.WriteLine($"(xi) IQR: {iqr}");
            Console.WriteLine($"(xii) Standard Deviation: {stdDev:F2}");
            Console.WriteLine($"(xiii) Summation of Divisions: {Math.Round(sumDiv, 2)}");

            // --- الجزء الثاني: التحقق من الأرقام الشاذه (Outliers) ---
            Console.WriteLine("\n=== Assignment 2: Outlier Check ===");
            double lowerBound = q1 - (1.5 * iqr);
            double upperBound = q3 + (1.5 * iqr);

            Console.WriteLine($"Lower Bound: {lowerBound}, Upper Bound: {upperBound}\n");

            foreach (double x in data)
            {
                if (x < lowerBound || x > upperBound)
                    Console.WriteLine($"Number {x} is an OUTLIER");
                else
                    Console.WriteLine($"Number {x} is NOT an outlier");
            }
        }

        // دالة  لحساب النسب المئوية 
        static double GetPercentile(double[] sortedData, double percentile)
        {
            int n = sortedData.Length;
            // نستخدم معادلة بسيطة للمواقع (Index)
            double index = (percentile / 100.0) * (n - 1);
            int low = (int)Math.Floor(index);
            int high = (int)Math.Ceiling(index);

            if (low == high) return sortedData[low];

            // حساب القيمة  لو كان المكان بين رقمين
            return sortedData[low] + (index - low) * (sortedData[high] - sortedData[low]);
        }
    }
}
