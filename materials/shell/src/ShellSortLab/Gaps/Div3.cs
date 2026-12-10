namespace ShellSortLab.Gaps;

public static class Div3
{
    public static List<long> Generate(int n)
    {
        var gaps = new List<long>();

        long h = n / 3;

        while (h >= 1)
        {
            gaps.Add(h);
            h /= 3;
        }

        if (!gaps.Contains(1))
        {
            gaps.Add(1);
        }

        return gaps;
    }
}