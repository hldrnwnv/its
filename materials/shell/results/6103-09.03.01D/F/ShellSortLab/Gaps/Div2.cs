namespace ShellSortLab.Gaps;

public static class Div2
{
    public static List<long> Generate(int n)
    {
        List<long> gaps = new List<long>();

        for (long gap = n / 2; gap > 0; gap /= 2)
        {
            gaps.Add(gap);
        }

        return gaps;
    }
}