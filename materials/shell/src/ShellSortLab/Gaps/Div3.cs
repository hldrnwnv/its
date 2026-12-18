namespace ShellSortLab.Gaps;

public static class Div3
{
    public static List<long> Generate(int n)
    {
        List<long> steps = new List<long>();

        for (long gap = n / 3; gap > 0; gap /= 3)
        {
            steps.Add(gap);
        }

        if (steps.Count == 0 || steps[steps.Count - 1] != 1)
        {
            steps.Add(1);
        }

        return steps;
    }
}