namespace ShellSortLab.Gaps;

public static class Div3
{
    public static List<long> Generate(int n)
    {
        List<long> gaps = new List<long>();

        for (long gap = n / 3; gap > 0; gap /= 3)
        {
            gaps.Add(gap);
        }

        if (n > 1 && !gaps.Contains(1))
        {
            gaps.Add(1);
        }

        return gaps;
    }
}