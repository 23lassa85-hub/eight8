// try
// {
//     Console.Write("Введите число A (>1): ");
//     double A = double.Parse(Console.ReadLine());
//     double sum = 0;
//     int N = 0;
//     for (int i = 1; sum <= A; i++)
//     {
//         sum += 1.0 / i;
//         N = i;
//     }
//     Console.WriteLine($"Наименьшее N = {N}");
//     Console.WriteLine($"Сумма = {sum:F4}");
// }
// catch (Exception ex)
// {
//     Console.WriteLine(ex.Message);
// }

Console.Write("Введите k: ");
int k = int.Parse(Console.ReadLine());
double P = 1;

for (int j = -1; j <= k; j++)
{
    double product = (j - j * j) * k / (j - 4);
    double sum = 0;
    for (int i = j; i <= k + 2; i++)
    {
        sum += Math.Cbrt(Math.Abs(i - 5) / Math.Abs(i - 7));
    }
    P *= product * sum;
}
Console.WriteLine($"P = {P:F2}");