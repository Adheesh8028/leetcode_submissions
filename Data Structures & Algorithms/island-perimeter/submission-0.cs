public class Solution {
    int n = 0;
    int l = 0;

    public int IslandPerimeter(int[][] grid) {
        n = 0;
        l = 0;

        bool[][] visited = new bool[grid.Length][];

        for (int i = 0; i < grid.Length; i++)
            visited[i] = new bool[grid[i].Length];

        for (int i = 0; i < grid.Length; i++) {
            for (int j = 0; j < grid[i].Length; j++) {
                if (grid[i][j] == 1 && !visited[i][j])
                    DFS(grid, visited, i, j);
            }
        }

        return 4 * n - 2 * l;
    }

    public void DFS(int[][] grid, bool[][] visited, int row, int col) {

        if (row < 0 || col < 0 ||
            row >= grid.Length || col >= grid[0].Length ||
            grid[row][col] == 0 || visited[row][col]) {
            return;
        }

        visited[row][col] = true;
        n++;

        // Count shared edges only once
        if (row > 0 && grid[row - 1][col] == 1)
            l++;

        if (col > 0 && grid[row][col - 1] == 1)
            l++;

        DFS(grid, visited, row + 1, col);
        DFS(grid, visited, row - 1, col);
        DFS(grid, visited, row, col + 1);
        DFS(grid, visited, row, col - 1);
    }
}