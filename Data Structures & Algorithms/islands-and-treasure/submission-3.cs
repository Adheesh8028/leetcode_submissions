public class Solution
{
    private Queue<(int,int)> q = new Queue<(int,int)>();

    public void islandsAndTreasure(int[][] grid)
    {
        int rows = grid.Length;
        int cols = grid[0].Length;

        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < cols; j++)
            {
                if (grid[i][j] == 0)
                {
                    q.Enqueue((i,j));
                }
            }
        }

        int[][]dirs = new int[][]{
            new int[] {1,0},
            new int[] {-1,0},
            new int[] {0,1},
            new int[] {0,-1}
        };

        while(q.Count > 0){
            var (i,j) = q.Dequeue();

            foreach(var item in dirs){
                int row = i + item[0];
                int col = j + item [1];

                if(row < 0 || col <0 || row>=rows || col>=cols || grid[row][col] !=int.MaxValue){
                    continue;
                }
                
                grid[row][col] = grid[i][j] +1;

                q.Enqueue((row,col));


                
            }

        }   
    }

    
}