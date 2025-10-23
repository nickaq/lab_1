using prac1.Models;

namespace prac1.Algorithms
{
    public interface IMatrixScalarMultiplier
    {
        Matrix Multiply(Matrix input, double scalar);
    }
}
