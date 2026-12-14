namespace ShellSortLab.Gaps;

public static class Div2
{
    public static List<long> Generate(int n)
    {
        const int k = 2;

        List<long> tmp = new List<long>();

        int h = n / k;
        while (h >= 1)
        {
            tmp.Add(h);
            h /= k;
        }

        return tmp;
    }
}
