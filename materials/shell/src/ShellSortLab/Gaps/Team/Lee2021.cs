namespace ShellSortLab.Gaps;

public static class Lee2021
{
    public static List<long> Generate(int n)
    {
        List<long> steps = new List<long>();
        const double gamma = 2.243609061420001;
        for (int k = 1; ; k++)
        {
            long h = (long)Math.Ceiling((Math.Pow(gamma, k) - 1.0) / (gamma - 1.0));
            if (h >= n)
            {
                break;
            }
            steps.Add(h);
        }
        return steps;
    }
}
