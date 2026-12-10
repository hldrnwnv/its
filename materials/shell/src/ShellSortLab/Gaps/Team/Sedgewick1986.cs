namespace ShellSortLab.Gaps;

public static class Sedgewick1986
{
    public static List<long> Generate(int n)
    {
        List<long> steps = new List<long>();
        long pow2 = 1;
        long pow4 = 1;

        // First sequence: 9 * 4^k - 9 * 2^k + 1
        while (true)
        {
            long h = 9 * pow4 - 9 * pow2 + 1;

            if (h >= n)
                break;

            if (h > 0)
                steps.Add(h);

            pow2 *= 2;
            pow4 *= 4;
        }

        // Second sequence: 4^k - 3 * 2^k + 1, starting at k = 2
        pow2 = 4;
        pow4 = 16;

        while (true)
        {
            long h = pow4 - 3 * pow2 + 1;

            if (h >= n)
                break;

            if (h > 0)
                steps.Add(h);

            pow2 *= 2;
            pow4 *= 4;
        }

        // Sort steps in descending order
        steps.Sort((a, b) => b.CompareTo(a));

        return steps;
    }
}
