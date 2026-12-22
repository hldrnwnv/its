namespace ShellSortLab.Gaps;

public static class Hibbard
{
    public static List<long> Generate(int n)
    {
        List<long> steps = new List<long>();
        for (int k = 1; ; k++)
        {
            long h = (1L << k) - 1;
            if (h >= n)
            {
                break;
            }
            steps.Add(h);
        }
        return steps;
    }
}
