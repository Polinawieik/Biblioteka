namespace Biblioteka
{
    public class MatrixHelper
    {
        public static double GetAverage(double[,] arr)
        {
            double totalSum = 0;
            for (int r = 0; r < 8; r++)
            {
                for (int c = 0; c < 3; c++)
                {
                    totalSum += arr[r, c];
                }
            }
            return totalSum / 24;
        }
    }
}
