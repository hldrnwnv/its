
namespace ShellSortLab.Gaps;

public static class Liu2026
{
    public static List<long> Generate(int n)
    {
        long[] sequence =
        {
            1, 3, 8, 20, 47, 116, 300, 585,
            1416, 3303, 7703, 17963, 41887,
            97670, 227746, 531052
        };

        List<long> steps = new List<long>();

        for (int i = sequence.Length - 1; i >= 0; i--)
        {
            if (sequence[i] < n)
            {
                steps.Add(sequence[i]);
            }
        }

        return steps;
    }
}

