namespace ShellSortLab.Sorting;

public static class ShellSort
{
    public static long Comparisons = 0;
    public static long Writes = 0;

    public static void ResetCounters()
    {
        Comparisons = 0;
        Writes = 0;
    }

    public static void SortCounted(int[] a, int[] gaps)
    {
        for (int gapIndex = 0; gapIndex < gaps.Length; gapIndex++)
        {
            int gap = gaps[gapIndex];
            for (int i = gap; i < a.Length; i++)
            {
                int temp = a[i];
                int j = i;
                while (j >= gap)
                {
                    Comparisons++; // Добавляем
                    if (a[j - gap] > temp)
                    {
                        a[j] = a[j - gap];
                        Writes++; // Добавляем
                        j -= gap;
                    }
                    else
                    {
                        break;
                    }
                }
                if (j != i)
                {
                    a[j] = temp;
                    Writes++; // Добаляем
                }
            }
        }
    }

    public static void SortPlain(int[] a, int[] gaps)
    {
        for (int gapIndex = 0; gapIndex < gaps.Length; gapIndex++)
        {
            int gap = gaps[gapIndex];
            for (int i = gap; i < a.Length; i++)
            {
                int temp = a[i];
                int j = i;
                while (j >= gap && a[j - gap] > temp)
                {
                    a[j] = a[j - gap];
                    j -= gap;
                }
                if (j != i)
                {
                    a[j] = temp;
                    Writes++; // Добавляем
                }
            }
        }
    }
}
