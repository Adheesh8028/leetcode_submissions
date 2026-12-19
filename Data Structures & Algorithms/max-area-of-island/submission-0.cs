public class Solution {
    public int MaxAreaOfIsland(int[][] grid) {
        
        int maxArea = 0;
        int rows = grid.Length;
        int cols =  grid[0].Length;

        for(int i = 0; i < rows; i++){
            for(int j = 0; j < cols; j++){
                if(grid[i][j] == 1){
                    int area =  DFS(grid, i, j);
                    maxArea = Math.Max(maxArea, area);
                }
            }
        }
        return maxArea;
    }
        public int DFS(int[][] grid, int row, int col){
            if(row < 0 || col < 0 ||
               row >= grid.Length || col >= grid[0].Length ||
               grid[row][col] == 0)return 0;

               grid[row][col] = 0;
               int area = 1;

               area += DFS(grid, row+1, col);
               area += DFS(grid, row-1, col);
               area += DFS(grid, row, col+1);
               area += DFS(grid, row, col-1);

               return area;
              
        }
    }

