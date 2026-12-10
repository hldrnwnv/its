namespace ShellSortLab.Gaps;

public static class Div2
{
    public static List<long> Generate(int n)
    {
        var gaps = new List<long>();

        long h = n / 2;

        while (h >= 1)
        {
            gaps.Add(h);
            h /= 2;
        }

        return gaps;
    }
}
