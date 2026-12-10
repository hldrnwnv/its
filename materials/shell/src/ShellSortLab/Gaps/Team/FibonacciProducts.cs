namespace ShellSortLab.Gaps;

public static class FibonacciProducts
{
    public static List<long> Generate(int n)
    {
        List<long> steps = new List<long>();
        long a = 1;
        long b = 1;

        while (true)
        {
            long h = a * b;

            if (h >= n)
                break;

            steps.Add(h);

            long next = a + b;
            a = b;
            b = next;
        }

        steps.Sort((x, y) => y.CompareTo(x));

        return steps;
    }
}
