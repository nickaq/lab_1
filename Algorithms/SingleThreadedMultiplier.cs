using prac1.Models;

namespace prac1.Algorithms
{
    public sealed class SingleThreadedMultiplier : IMatrixScalarMultiplier
    {
        public Matrix Multiply(Matrix input, double scalar)
        {
            var rows = input.Rows;
            var cols = input.Cols;
            var result = new Matrix(rows, cols);

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    result[i, j] = input[i, j] * scalar;
                }
            }

            return result;
        }
    }
}
