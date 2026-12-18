namespace ShellSortLab.Gaps;

public static class Div3
{
    public static List<long> Generate(int n)
    {
        const int k = 3;

        List<long> tmp = new List<long>();

        int h = n / k;
        while (h >= 1)
        {
            tmp.Add(h);
            h /= k;
        }

        tmp.Add(1);
        return tmp;
    }
}
