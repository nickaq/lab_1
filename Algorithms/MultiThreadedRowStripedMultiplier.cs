using System;
using System.Collections.Generic;
using System.Threading;
using prac1.Models;

namespace prac1.Algorithms
{
    public sealed class MultiThreadedRowStripedMultiplier : IMatrixScalarMultiplier
    {
        private readonly int _requestedThreads;

        public MultiThreadedRowStripedMultiplier(int threads)
        {
            _requestedThreads = Math.Max(1, threads);
        }

        public Matrix Multiply(Matrix input, double scalar)
        {
            int rows = input.Rows;
            int cols = input.Cols;
            var result = new Matrix(rows, cols);

            int threadCount = Math.Min(_requestedThreads, Math.Max(1, rows));
            if (threadCount == 1)
            {
                for (int i = 0; i < rows; i++)
                    for (int j = 0; j < cols; j++)
                        result[i, j] = input[i, j] * scalar;
                return result;
            }

            var threads = new List<Thread>(threadCount);
            for (int t = 0; t < threadCount; t++)
            {
                int threadId = t;
                var th = new Thread(() => MultiplyStripe(input, scalar, result, threadId, threadCount, rows, cols))
                {
                    IsBackground = true
                };
                threads.Add(th);
            }

            foreach (var th in threads) th.Start();
            foreach (var th in threads) th.Join();

            return result;
        }

        private static void MultiplyStripe(Matrix input, double scalar, Matrix output, int threadId, int threadCount, int totalRows, int cols)
        {
            for (int i = threadId; i < totalRows; i += threadCount)
            {
                for (int j = 0; j < cols; j++)
                {
                    output[i, j] = input[i, j] * scalar;
                }
            }
        }
    }
}
