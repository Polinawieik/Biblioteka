
using Biblioteka;

double[,] table = new double[8, 3];

Console.WriteLine("Введите элементы матрицы 8 на 3:");
for (int r = 0; r < 8; r++)
{
    for (int c = 0; c < 3; c++)
    {
        Console.Write($"Элемент [{r},{c}]: ");
        table[r, c] = double.Parse(Console.ReadLine()!);
    }
}
Console.WriteLine();
Console.WriteLine("Исходная матрица:");
for (int r = 0; r < 8; r++)
{
    for (int c = 0; c < 3; c++)
    {
        Console.Write(table[r, c] + "\t");
    }
    Console.WriteLine();
}
double avgResult = MatrixHelper.GetAverage(table);
Console.WriteLine();
Console.WriteLine($"Среднее арифметическое элементов матрицы: {avgResult}");
