public class Solution {
    public int NumIslands(char[][] grid) {
        if(grid == null || grid.Length ==0) return 0;
       int count = 0;
       int rows = grid.Length;
       int cols = grid[0].Length;

       for(int i = 0; i < rows; i++){
        for(int j = 0; j < cols; j++){
            if(grid[i][j] == '1'){
                count++;
            }
            DFS(grid,i,j);
        }
       } 
       return count;
    }
    public void DFS(char[][] grid, int row, int col){
         if(row < 0 || col < 0 ||
            row >= grid.Length || col >= grid[0].Length ||
            grid[row][col] == '0' )
            return;
        
        grid[row][col] = '0';
        DFS(grid, row + 1, col);
        DFS(grid, row - 1, col);
        DFS(grid, row, col + 1);
        DFS(grid, row, col - 1);


    }
}
