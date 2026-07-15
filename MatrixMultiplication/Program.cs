using System.Threading.Tasks;
using System.Numerics;

namespace MatrixMultiplication
{
    public class Program
    {
        static void Main(string[] args)
        {
            double[,] matrix1 =
            {
                {1.5, 2.5},
                {3.5, 4.5}
            };

            double[,] matrix2 =
            {
                {5.5, 6.5},
                {7.5, 8.5}
            };

            Result(matrix1, matrix2);

            Console.ReadLine();
        }

        static async void Result<T>(T[,] matrix1, T[,] matrix2) where T : INumber<T>
        {

            T[,] result = await MultiplyMatricesAsync(matrix1, matrix2);

            Console.WriteLine("Результат:");

            for (int i = 0; i < result.GetLength(0); i++)
            {
                for (int j = 0; j < result.GetLength(1); j++)
                {
                    Console.Write(result[i, j] + " ");
                }
                Console.WriteLine();
            }
        }

        static async Task<T[,]> MultiplyMatricesAsync<T>(T[,] matrix1, T[,] matrix2) where T : INumber<T>
        {
            return await Task.Run(() =>
            {
                int rows = matrix1.GetLength(0);
                int cols = matrix2.GetLength(1);
                int common = matrix1.GetLength(1);

                T[,] result = new T[rows, cols];

                for (int i = 0; i < rows; i++)
                {
                    for (int j = 0; j < cols; j++)
                    {
                        for (int k = 0; k < common; k++)
                        {
                            result[i, j] += matrix1[i, k] * matrix2[k, j];
                        }
                    }
                }

                return result;
            });
        }
    }
}
