namespace ShellSortLab.Gaps;

public static class Liu2026
{
    public static List<long> Generate(int n)
    {
        List<long> steps = new List<long>();

        long[] gaps = {
            1, 3, 8, 20, 47, 116, 300,
            585, 1416, 3303, 7703, 17963, 41887
        };

        foreach (long gap in gaps)
        {
            if (gap < n)
            {
                steps.Add(gap);
            }
        }

        steps.Reverse();

        return steps;
    }
}