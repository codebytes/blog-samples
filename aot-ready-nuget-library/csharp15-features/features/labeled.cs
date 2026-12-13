public static class Use
{
    public static int X(int[][] grid)
    {
        int n = 0;
        outer: for (int r = 0; r < grid.Length; r++)
        {
            for (int c = 0; c < grid[r].Length; c++)
            {
                if (grid[r][c] < 0) continue outer;
                if (grid[r][c] == 99) break outer;
                n++;
            }
        }
        return n;
    }
}
