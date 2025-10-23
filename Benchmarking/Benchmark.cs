using System;
using System.Diagnostics;
using prac1.Algorithms;
using prac1.Models;

namespace prac1.Benchmarking
{
    public static class Benchmark
    {
        public static double Run(IMatrixScalarMultiplier multiplier, Matrix input, double scalar, int repeats = 3)
        {
            if (repeats < 1) repeats = 1;

            // Warm-up
            _ = multiplier.Multiply(input, scalar);

            var sw = new Stopwatch();
            double totalMs = 0.0;
            for (int i = 0; i < repeats; i++)
            {
                GC.Collect();
                GC.WaitForPendingFinalizers();
                GC.Collect();

                sw.Restart();
                _ = multiplier.Multiply(input, scalar);
                sw.Stop();
                totalMs += sw.Elapsed.TotalMilliseconds;
            }

            return totalMs / repeats;
        }
    }
}
