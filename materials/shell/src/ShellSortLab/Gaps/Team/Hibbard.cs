namespace ShellSortLab.Gaps;

public static class Hibbard
{
    public static List<long> Generate(int n)
    {
        List<long> steps = new List<long>();

        for (int k = 1; k <= n; k++)
        {
            steps.Add((long)(Math.Pow(2, k) - 1));
        }

        return steps;
    }
}
