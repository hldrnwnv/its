namespace ShellSortLab.Gaps;

public static class PrimesWithOne
{
    public static List<long> Generate(int n)
    {
        List<long> steps = new List<long>();
        steps.Add(1);
        for (int candidate = 2; candidate < n; candidate++)
        {
            bool isPrime = true;
            for (int divisor = 2; (long)divisor * divisor <= candidate; divisor++)
            {
                if (candidate % divisor == 0)
                {
                    isPrime = false;
                    break;
                }
            }
            if (isPrime)
            {
                steps.Add(candidate);
            }
        }
        return steps;
    }
}
