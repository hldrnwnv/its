namespace ShellSortLab.Gaps;

public static class FibonacciProducts
{
    public static List<long> Generate(int n)
    {
        List<long> steps = new List<long>();
        long a = 1, b = 1;                     // F1 = F2 = 1
        while (true)
        {
            long product = a * b;
            if (product >= n) break;          // берём только шаги меньше n
            steps.Add(product);
            long next = a + b;
            a = b;
            b = next;
        }
        steps.Reverse();                      // убывающий порядок
        return steps;
    }
}