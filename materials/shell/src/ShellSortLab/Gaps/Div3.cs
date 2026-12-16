namespace ShellSortLab.Gaps;

public static class Div3
{
    public static List<long> Generate(int n)
    {
        const long k = 3;
        List<long> results = new List<long>();
        long h = n / k;
        while (h>=1)
        {
            results.Add(h);
            h = h / k;
        }
        return results;
    }
}
