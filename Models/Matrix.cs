using System;

namespace prac1.Models
{
    public sealed class Matrix
    {
        public int Rows { get; }
        public int Cols { get; }
        public double[,] Data { get; }

        public Matrix(int rows, int cols)
        {
            if (rows <= 0 || cols <= 0) throw new ArgumentOutOfRangeException();
            Rows = rows;
            Cols = cols;
            Data = new double[rows, cols];
        }

        public double this[int r, int c]
        {
            get => Data[r, c];
            set => Data[r, c] = value;
        }

        public static Matrix Random(int rows, int cols, int? seed = null, double min = -1.0, double max = 1.0)
        {
            var rnd = seed.HasValue ? new Random(seed.Value) : new Random();
            var m = new Matrix(rows, cols);
            double range = max - min;
            for (int i = 0; i < rows; i++)
                for (int j = 0; j < cols; j++)
                    m.Data[i, j] = min + rnd.NextDouble() * range;
            return m;
        }
    }
}
