using System;
using System.Diagnostics;
using prac1.Models;
using prac1.Algorithms;
using prac1.Benchmarking;

namespace prac1
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            if (args.Length == 0)
            {
                var sizes = new[] { 500, 1000, 2000 };
                var maxHw = Math.Max(1, Environment.ProcessorCount);
                var threadOptions = new[] { 1, Math.Min(2, maxHw), Math.Min(4, maxHw), maxHw };
                RunDefaultBenchmarks(sizes, threadOptions);
                return;
            }

            int rows = 1000;
            int cols = 1000;
            double scalar = 2.5;
            int threads = Math.Max(1, Environment.ProcessorCount);
            int repeats = 3;

            for (int i = 0; i < args.Length - 1; i += 2)
            {
                var key = args[i].Trim().ToLowerInvariant();
                var val = args[i + 1];
                switch (key)
                {
                    case "--rows":
                        rows = int.Parse(val);
                        break;
                    case "--cols":
                        cols = int.Parse(val);
                        break;
                    case "--scalar":
                        scalar = double.Parse(val);
                        break;
                    case "--threads":
                        threads = Math.Max(1, int.Parse(val));
                        break;
                    case "--repeats":
                        repeats = Math.Max(1, int.Parse(val));
                        break;
                }
            }

            var matrix = Matrix.Random(rows, cols, seed: 42);
            var single = new SingleThreadedMultiplier();
            var multi = new MultiThreadedRowStripedMultiplier(threads);

            var singleMs = Benchmark.Run(single, matrix, scalar, repeats);
            var multiMs = Benchmark.Run(multi, matrix, scalar, repeats);
            var speedup = singleMs / multiMs;

            Console.WriteLine($"Size: {rows}x{cols}");
            Console.WriteLine($"Scalar: {scalar}");
            Console.WriteLine($"Single-thread: {singleMs:F2} ms");
            Console.WriteLine($"Multi-thread ({threads} threads): {multiMs:F2} ms");
            Console.WriteLine($"Speedup: {speedup:F3}x");
        }

        private static void RunDefaultBenchmarks(int[] sizes, int[] threadOptions)
        {
            Console.WriteLine("Matrix-scalar multiplication with row-striped partitioning");
            Console.WriteLine($"Logical processors: {Environment.ProcessorCount}");
            Console.WriteLine();

            foreach (var n in sizes)
            {
                var a = Matrix.Random(n, n, seed: 123);
                double s = 2.0;

                var single = new SingleThreadedMultiplier();
                var tSingle = Benchmark.Run(single, a, s, repeats: 3);

                Console.WriteLine($"Size {n}x{n}:");
                Console.WriteLine($"  Single-thread: {tSingle:F2} ms");

                foreach (var t in threadOptions)
                {
                    var threads = Math.Max(1, t);
                    var multi = new MultiThreadedRowStripedMultiplier(threads);
                    var tMulti = Benchmark.Run(multi, a, s, repeats: 3);
                    var speedup = tSingle / tMulti;
                    Console.WriteLine($"  Threads = {threads,-2}: {tMulti,8:F2} ms  |  Speedup = {speedup:F3}x");
                }

                Console.WriteLine();
            }
        }
    }
}
