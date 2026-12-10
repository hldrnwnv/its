namespace ShellSortLab.Gaps;

public static class Ciura
{
    public static List<long> Generate(int n)
    {
        List<long> steps = new List<long>();
        long[] seed = { 1, 4, 10, 23, 57, 132, 301, 701, 1750 };
        foreach (long h in seed)
        {
            steps.Add(h);
        }
        long last = seed[^1];
        while (last < n)
        {
            last = last * 9 / 4;
            steps.Add(last);
        }
        return steps;
    }
}
