public class Solution {
    public int OrangesRotting(int[][] grid) {
       int rows = grid.Length;
       int cols = grid[0].Length;
       int fresh = 0;
       int minutes = 0;
       Queue<(int,int)> queue = new Queue<(int,int)>();
       for(int i = 0; i < rows; i++){
        for(int j = 0; j < cols; j++){
            if(grid[i][j] == 2){
              queue.Enqueue((i,j));
            }
            if(grid[i][j] == 1)fresh++;
        }
       }
       int[][] directions = {
        new int[]{1, 0},
        new int[]{-1, 0},
        new int[]{0, 1},
        new int[]{0, -1}
       };
       while(queue.Count > 0 && fresh > 0){
         int size = queue.Count;

         for(int i = 0; i < size; i++){
            var(row,col) = queue.Dequeue();

            foreach(var dir in directions){
                int newRow = row + dir[0];
                int newCol = col + dir[1];

                if(newRow >= rows || newCol >= cols ||
                 newCol < 0 || newRow < 0){
                    continue;
                }
                if(grid[newRow][newCol] != 1){
                    continue;
                }
                grid[newRow][newCol] = 2;
                fresh--;

                queue.Enqueue((newRow, newCol));
            }
         }
         minutes++;
       } 
       return fresh == 0? minutes : -1;
    }
}
